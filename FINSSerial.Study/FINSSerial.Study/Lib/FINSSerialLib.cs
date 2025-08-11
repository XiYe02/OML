using FINSSerial.Study.Lib.Common;
using FINSSerial.Study.Lib.ParameterModels;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINSSerial.Study.Lib
{
    /// <summary>
    /// fins串口通信库封装
    /// </summary>
    public class FINSSerialLib
    {
        private SerialPort SerialPort;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="portName">串口名称</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="parity">校验</param>
        /// <param name="dataBits">数据位</param>
        /// <param name="stopBits">停止位</param>
        public FINSSerialLib(string portName = "COM1", int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            SerialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
        }

        /// <summary>
        /// 打开
        /// </summary>
        public void Open()
        {
            if (!SerialPort.IsOpen)
            {
                SerialPort.Open();
            }
        }

        /// <summary>
        /// 关闭
        /// </summary>
        public void Close()
        {
            if (SerialPort.IsOpen)
            {
                SerialPort.Close();
            }
        }

        //1、先封装 2、方便调用的角度去优化
        /// <summary>
        /// 单地址连续读
        /// </summary>
        /// <param name="unit">单元号(0-99)</param>
        /// <param name="area">存储区</param>
        /// <param name="wordAddr">word地址</param>
        /// <param name="bitAddr">bit地址</param>
        /// <param name="count">读取个数</param>
        /// <returns>数据byte数组</returns>
        public byte[] Read(short unit, Areas area, short wordAddr, byte bitAddr, short count)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header

            strCmd += $"0101{((byte)area).ToString("X2")}{wordAddr.ToString("X4")}{bitAddr.ToString("X2")}{count.ToString("X4")}";//fins command

            //校验位
            strCmd += FCS(strCmd);

            //结束
            strCmd += "*\r";

            //1、发送并接收
            string rstStr = WriteAndRead(strCmd);
            //2、检查并校验
            CheckRst(rstStr);

            //3、解析数据
            //3.1取出数据字符串 转成byte[] 如，[0x00,0x7B]
            byte[] rstBytes = Convert.FromHexString(rstStr.Substring(23, rstStr.Length - 27));
            return rstBytes;
        }

        /// <summary>
        /// 返回的short数组
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public short[] ReadShort(short unit, Areas area, short wordAddr, byte bitAddr, short count)
        {
            byte[] readBytes = Read(unit, area, wordAddr, bitAddr, count);//欧姆龙 是大端
                                                                          //0 [0][1]
                                                                          //1 [2][3]
            short[] result = new short[count];

            for (int i = 0; i < count; i++)
            {
                //BitConverter 小端
                result[i] = BitConverter.ToInt16([readBytes[i * 2 + 1], readBytes[i * 2]]);
            }

            return result;
        }

        /// <summary>
        /// 读输出结果是int（C#）
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public int[] ReadInt(short unit, Areas area, short wordAddr, byte bitAddr, short count)
        {

            byte[] readBytes = Read(unit, area, wordAddr, bitAddr, (short)(count * 2));//欧姆龙 是大端
                                                                                       //0 [0][1]
                                                                                       //1 [2][3]
            int[] result = new int[count];

            for (int i = 0; i < count; i++)
            {
                //BitConverter 小端
                result[i] = BitConverter.ToInt32([readBytes[i * 4 + 3], readBytes[i * 4 + 2], readBytes[i * 4 + 1], readBytes[i * 4]]);
            }

            return result;
        }

        /// <summary>
        /// 返回的bool数组
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public bool[] ReadBool(short unit, Areas area, short wordAddr, byte bitAddr, short count)
        {
            byte[] readBytes = Read(unit, area, wordAddr, bitAddr, count);//欧姆龙 是大端
            bool[] result = new bool[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = (readBytes[i] == 0x01);
            }

            return result;
        }

        /// <summary>
        /// 多地址非连续读
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="multiReadParas"></param>
        public void MultiRead(short unit, params MultiReadPara[] multiReadParas)
        {
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0104";

            foreach (MultiReadPara curPara in multiReadParas)
            {
                strCmd += $"{((byte)curPara.Area).ToString("X2")}{curPara.WordAddr.ToString("X4")}{curPara.BitAddr.ToString("X2")}";
            }

            //校验位
            strCmd += FCS(strCmd);

            //结束
            strCmd += "*\r";

            //1、发送并接收
            string rstStr = WriteAndRead(strCmd);

            //2、检查并校验
            CheckRst(rstStr);

            //3、解析
            rstStr = rstStr.Substring(23, rstStr.Length - 27);
            byte[] rstBytes = Convert.FromHexString(rstStr);//所有的数据字节
            int startIndex = 0;//起始位置
            foreach (MultiReadPara curPara in multiReadParas)
            {
                if (curPara.DataType == DataType.Word)
                {
                    //curPara.ReadData = rstBytes.Skip(startIndex + 1).Take(2).Reverse().ToArray();
                    curPara.ReadData = BitConverter.ToInt16(rstBytes.Skip(startIndex + 1).Take(2).Reverse().ToArray());//跳过startIndex + 1个，取2个。
                    startIndex += 3;//偏移
                }
                if (curPara.DataType == DataType.Bit)
                {
                    byte[] curBytes = rstBytes.Skip(startIndex + 1).Take(1).ToArray();
                    curPara.ReadData = (curBytes[0] == 0x01);
                    startIndex += 2;//偏移
                }
            }
        }

        /// <summary>
        /// 写
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="count"></param>
        /// <param name="valueBytes">要写进去的byte[]</param>
        public void Write(short unit, Areas area, short wordAddr, byte bitAddr, short count, byte[] valueBytes)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            #region 基本数据验证
            DataType dataType = GetDataTypeByArea(area);
            if (dataType == DataType.Word)
            {
                if (valueBytes.Length != count * 2)
                {
                    throw new Exception("数据错误");
                }
            }

            if (dataType == DataType.Bit)
            {
                if (valueBytes.Length != count)
                {
                    throw new Exception("数据错误");
                }
            }
            #endregion
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += $"0102{((byte)area).ToString("X2")}{wordAddr.ToString("X4")}{bitAddr.ToString("X2")}{count.ToString("X4")}";//fins command

            foreach (byte curByte in valueBytes) //拼接值字符串
            {
                strCmd += curByte.ToString("X2");
            }

            //校验位
            strCmd += FCS(strCmd);

            //结束
            strCmd += "*\r";

            //1、发送并接收
            string rstStr = WriteAndRead(strCmd);
            //2、检查并校验
            CheckRst(rstStr);
        }

        /// <summary>
        /// 写short数组
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="shorts"></param>
        /// <exception cref="Exception"></exception>
        public void WriteShort(short unit, Areas area, short wordAddr, byte bitAddr,  short[] shorts)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            List<byte> list = new List<byte>();
            foreach (short curShort in shorts)
            {
                list.AddRange(BitConverter.GetBytes(curShort).Reverse());
            }

            Write(unit, area, wordAddr, bitAddr, (short)shorts.Length, list.ToArray());
        }

        /// <summary>
        /// 写bool数组
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="shorts"></param>
        /// <exception cref="Exception"></exception>
        public void WriteBool(short unit, Areas area, short wordAddr, byte bitAddr, bool[] bools)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            List<byte> list = new List<byte>();
            foreach (bool curBool in bools)
            {
                if (curBool)
                {
                    list.Add(0x01);
                }
                else
                {
                    list.Add(0x00);
                }
            }

            Write(unit, area, wordAddr, bitAddr, (short)bools.Length, list.ToArray());
        }

        /// <summary>
        /// 读取时钟
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public DateTime ReadClock(short unit)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0701";//command

            //校验位
            strCmd += FCS(strCmd);

            //结束
            strCmd += "*\r";

            //1、发送并接收
            string rstStr = WriteAndRead(strCmd);
            //2、检查并校验
            CheckRst(rstStr);
            //3、解析
            rstStr = rstStr.Substring(23, rstStr.Length-27);

            return Convert.ToDateTime($"20{rstStr.Substring(0,2)}-{rstStr.Substring(2,2)}-{rstStr.Substring(4,2)} {rstStr.Substring(6,2)}:{rstStr.Substring(8,2)}:{rstStr.Substring(10,2)}");
      
        }

        /// <summary>
        /// 设置时钟
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="dt"></param>
        public void WriteClock(short unit, DateTime dt)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0702";//command
            strCmd += dt.ToString("yyMMddHHmmss");
            //校验位
            strCmd += FCS(strCmd);

            //结束
            strCmd += "*\r";

            //1、发送并接收
            string rstStr = WriteAndRead(strCmd);
            //2、检查并校验
            CheckRst(rstStr);
        }

        /// <summary>
        /// 启动PLC
        /// </summary>
        /// <param name="unit"></param>
        /// <param name="runModel"></param>
        public void PLCRun(short unit,  RunModel runModel)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += $"0401FFFF{((byte)runModel).ToString("X2")}";//command
          
            //校验位
            strCmd += FCS(strCmd);

            //结束
            strCmd += "*\r";

            //1、发送并接收
            string rstStr = WriteAndRead(strCmd);
            //2、检查并校验
            CheckRst(rstStr);
        }

        /// <summary>
        /// 停止PLC
        /// </summary>
        /// <param name="unit"></param>
        public void PLCStop(short unit)
        {
            if (!SerialPort.IsOpen)
            {
                throw new Exception("先打开串口");
            }

            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0402FFFF";//command

            //校验位
            strCmd += FCS(strCmd);

            //结束
            strCmd += "*\r";

            //1、发送并接收
            string rstStr = WriteAndRead(strCmd);
            //2、检查并校验
            CheckRst(rstStr);
        }

        /// <summary>
        /// 生成校验位
        /// </summary>
        /// <param name="cmd"></param>
        /// <returns></returns>
        private string FCS(string cmd)
        {
            //将byte[]的每个都进行异或运行
            //0000 0001
            //0000 0010  0000 0011
            //0000 0100  0000 0100

            //0000   0111  0x07   "07"
            byte[] bytes = Encoding.ASCII.GetBytes(cmd);
            byte rstByte = bytes[0];

            for (int i = 1; i < bytes.Length; i++)
            {
                rstByte ^= bytes[i];
            }

            return rstByte.ToString("X2");
        }

        /// <summary>
        /// 发送命令并返回结果(字符串)
        /// </summary>
        /// <param name="cmd">命令</param>
        /// <returns>所有的字符串</returns>
        private string WriteAndRead(string cmd)
        {
            //转成ASCII byte[]
            byte[] writeBytes = Encoding.ASCII.GetBytes(cmd);
            SerialPort.Write(writeBytes, 0, writeBytes.Length);

            //接收
            List<byte> readByteList = new List<byte>();//一个一个byte，读了以后放到该list
            bool isReading = false;//是否正在读一条报文
            while (true)
            {
                byte readByte = (byte)SerialPort.ReadByte();
                if (!isReading && readByte == 0x40)//@符号开头
                {
                    isReading = true;//正在读一条报文
                }

                if (!isReading)//不是正在，直接下一个
                {
                    continue;//
                }

                readByteList.Add(readByte);

                //回车结束
                if (readByteList.Count > 23 && readByteList[readByteList.Count - 1] == 0x0D)
                {
                    break;
                }
            }

            //返回的整个字符串
            return Encoding.ASCII.GetString(readByteList.ToArray());
        }

        /// <summary>
        /// 错误检查
        /// </summary>
        /// <param name="rstStr">返回的所有结果字符串</param>
        private void CheckRst(string rstStr)
        {
            //1、检查是否出错
            string errorCodeStr = rstStr.Substring(19, 4);
            if (errorCodeStr != "0000")
            {
                if (ErrorDic.ErrorMsg.ContainsKey(errorCodeStr))
                {
                    throw new Exception(ErrorDic.ErrorMsg[errorCodeStr]);
                }
                else
                {
                    throw new Exception("读取出错,未知错误");
                }
            }

            //2、校验
            string readFcs = rstStr.Substring(rstStr.Length - 4, 2);//返回的校验位
            string generateGcs = FCS(rstStr.Substring(0, rstStr.Length - 4));//根据返回的数据(不包括校验位和结束位)生成的校验位
            if (readFcs != generateGcs)
            {
                throw new Exception("数据被篡改");
            }
        }

        /// <summary>
        /// 根据存储区确定数据类型(word、 bit)
        /// </summary>
        /// <param name="area"></param>
        /// <returns></returns>
        private DataType GetDataTypeByArea(Areas area)
        {
            switch (area)
            {
                case Areas.DWord:
                case Areas.CIOWrod:
                    return DataType.Word;

                case Areas.DBit:
                case Areas.CIOBit:
                    return DataType.Bit;

                default:
                    return DataType.Word;
            }
        }

    }
}
