using FinsTcp.Study.Lib.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace FinsTcp.Study.Lib
{
    public class FinsTcpLib
    {
        private Socket socket;

        private byte pcIPCode = 0x01, plcIPcode;//pcIPCode 上位机ip末位;plcIPcode PLC ip末位

        public bool IsConnected = false;//是否连接

        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <param name="timeout">接收数据超时时间，毫秒</param>
        public void Open(string ip, int port, int timeout = 1000)
        {
            socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            socket.ReceiveTimeout = timeout;
            socket.Connect(IPAddress.Parse(ip), port);//三次握手

            //127.0.0.1
            byte[] connBytes =
             [
             //FINS
                0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x0C,

                //功能码
                0x00,
                0x00,
                0x00,
                0x00,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,

                 //本机ip地址末位 192.168.0.100
                0x00,
                0x00,
                0x00,
                pcIPCode,
                ];

            socket.Send(connBytes);

            byte[] recBytes = new byte[24];//接收
            //1、接收
            socket.Receive(recBytes);
            //2、是否出错
            string errCode = recBytes[12].ToString("X2") + recBytes[13].ToString("X2") + recBytes[14].ToString("X2") + recBytes[15].ToString("X2");
            if (errCode != "00000000")
            {
                if (ErrorDic.FinsTcpHeaderErrors.ContainsKey(errCode))
                {
                    throw new Exception(ErrorDic.FinsTcpHeaderErrors[errCode]);
                }
                else
                {
                    throw new Exception("未知错误");
                }
            }
            //3、解析
            plcIPcode = recBytes[23];//正常 最后一个

            IsConnected = true;//已连接
        }

        /// <summary>
        /// 关闭
        /// </summary>
        public void Close()
        {
            if (socket != null && socket.Connected)
            {
                socket.Close();

                IsConnected = false;
            }
        }

        /// <summary>
        /// 单地址连续读short
        /// </summary>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public short[] ReadShort(Areas area, short wordAddr, short count)
        {
            #region 数据验证
            DataType dataType = GetDataType(area);
            if (dataType != DataType.Word)
            {
                throw new Exception("存储区错误");
            }
            #endregion

            if (socket == null || !socket.Connected)
            {
                throw new Exception("请先打开");
            }

            byte[] wordAddrBytes = BitConverter.GetBytes(wordAddr);//BitConverter 小端.word地址字节
            byte[] countBytes = BitConverter.GetBytes(count);//个数字节

            byte[] readBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x1A,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                plcIPcode,//目标(PLC)IP地址的末位

                0x00,//目标单位地址
                0x00,//源网络地址
                pcIPCode,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                //读 d5 word
                0x01,
                0x01,

             (byte)area,

                wordAddrBytes[1],//word地址 
                wordAddrBytes[0],

                0x00,//bit地址

                countBytes[1],//读取个数
                countBytes[0]

                #endregion
          ];

            byte[] dataByte = SendAndRec(readBytes);//取出数据
            //解析
            short[] rst = new short[count];
            for (int i = 0; i < count; i++)
            {
                rst[i] = BitConverter.ToInt16([dataByte[i * 2 + 1], dataByte[i * 2]]);
            }

            return rst;
        }

        /// <summary>
        /// 单地址连续读bool
        /// </summary>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public bool[] ReadBool(Areas area, short wordAddr, byte bitAddr, short count)
        {
            #region 数据验证
            DataType dataType = GetDataType(area);
            if (dataType != DataType.Bit)
            {
                throw new Exception("存储区错误");
            }
            #endregion

            if (socket == null || !socket.Connected)
            {
                throw new Exception("请先打开");
            }

            byte[] wordAddrBytes = BitConverter.GetBytes(wordAddr);//BitConverter 小端.word地址字节
            byte[] countBytes = BitConverter.GetBytes(count);//个数字节

            byte[] readBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x1A,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                plcIPcode,//目标(PLC)IP地址的末位

                0x00,//目标单位地址
                0x00,//源网络地址
                pcIPCode,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                //读 d5 word
                0x01,
                0x01,

             (byte)area,

                wordAddrBytes[1],//word地址 
                wordAddrBytes[0],

                bitAddr,//bit地址

                countBytes[1],//读取个数
                countBytes[0]

                #endregion
          ];

            byte[] dataByte = SendAndRec(readBytes);//取出数据
            //解析
            bool[] rst = new bool[count];
            for (int i = 0; i < count; i++)
            {
                rst[i] = (dataByte[i] == 0x01);
            }

            return rst;
        }

        /// <summary>
        /// 多地址非连续读
        /// </summary>
        /// <param name="multiReadParas"></param>
        public void MultiRead(params MultiReadParas[] multiReadParas)
        {
            if (socket == null || !socket.Connected)
            {
                throw new Exception("请先打开");
            }

            int len = 20 + multiReadParas.Length * 4;//后面的字节长度
            byte[] lenBytes = BitConverter.GetBytes(len);

            List<byte> readBytes = [
                #region FINSTCP Header
                //FINS
                0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                lenBytes[3],
                lenBytes[2],
                lenBytes[1],
                lenBytes[0],

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                plcIPcode,//目标(PLC)IP地址的末位

                0x00,//目标单位地址
                0x00,//源网络地址
                pcIPCode,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                0x01,
                0x04,

                #endregion
            ];

            #region 组装参数报文
            foreach (MultiReadParas curPara in multiReadParas)
            {
                //存储区
                readBytes.Add((byte)curPara.Area);

                //word地址
                byte[] wordAddrBytes = BitConverter.GetBytes(curPara.WordAddr).Reverse().ToArray();
                readBytes.AddRange(wordAddrBytes);

                //bit地址
                readBytes.Add(curPara.BitAddr);
            }
            #endregion

            //取出数据
            byte[] dataByte = SendAndRec(readBytes.ToArray());
            //解析
            int startIndex = 0;//偏移量

            foreach (MultiReadParas curPara in multiReadParas)
            {
                if (curPara.DataType == DataType.Word)
                {
                    byte[] dataBytes = dataByte.Skip(startIndex + 1).Take(2).Reverse().ToArray();
                    curPara.RstData = BitConverter.ToInt16(dataBytes);
                    startIndex += 3;
                }
                if (curPara.DataType == DataType.Bit)
                {
                    byte[] dataBytes = dataByte.Skip(startIndex + 1).Take(1).ToArray();
                    curPara.RstData = (dataBytes[0] == 0x01);
                    startIndex += 2;
                }
            }
        }

        /// <summary>
        /// 写short
        /// </summary>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="shorts"></param>
        public void WriteShort(Areas area, short wordAddr, short[] shorts)
        {
            #region 数据验证
            DataType dataType = GetDataType(area);
            if (dataType != DataType.Word)
            {
                throw new Exception("存储区错误");
            }
            #endregion

            if (socket == null || !socket.Connected)
            {
                throw new Exception("请先打开");
            }

            //字节长度
            int len = 26 + shorts.Length * 2;
            byte[] lenBytes = BitConverter.GetBytes(len);

            //word地址
            byte[] wordAddrBytes = BitConverter.GetBytes(wordAddr);

            //个数
            byte[] countBytes = BitConverter.GetBytes((short)shorts.Length);

            List<byte> writeBytes = [
                #region FINSTCP Header
                //FINS
                0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                lenBytes[3],
                lenBytes[2],
                lenBytes[1],
                lenBytes[0],

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                plcIPcode,//目标(PLC)IP地址的末位

                0x00,//目标单位地址
                0x00,//源网络地址
                pcIPCode,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                0x01,
                0x02,

                (byte)area,

                wordAddrBytes[1],
                 wordAddrBytes[0],

                 0x00,

                 countBytes[1],//个数
                 countBytes[0],
                #endregion
            ];

            #region 组装参数报文
            foreach (short curShort in shorts)
            {
                byte[] valBytes = BitConverter.GetBytes(curShort).Reverse().ToArray();
                writeBytes.AddRange(valBytes);
            }
            #endregion

            byte[] recByte = SendAndRec(writeBytes.ToArray());
        }

        /// <summary>
        /// 写bool
        /// </summary>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="bitAddr"></param>
        /// <param name="bools"></param>
        public void WriteBool(Areas area, short wordAddr, byte bitAddr, bool[] bools)
        {
            #region 数据验证
            DataType dataType = GetDataType(area);
            if (dataType != DataType.Bit)
            {
                throw new Exception("存储区错误");
            }
            #endregion

            if (socket == null || !socket.Connected)
            {
                throw new Exception("请先打开");
            }

            //字节长度
            int len = 26 + bools.Length;
            byte[] lenBytes = BitConverter.GetBytes(len);

            //word地址
            byte[] wordAddrBytes = BitConverter.GetBytes(wordAddr);

            //个数
            byte[] countBytes = BitConverter.GetBytes((short)bools.Length);

            List<byte> writeBytes = [
                #region FINSTCP Header
                //FINS
                0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                lenBytes[3],
                lenBytes[2],
                lenBytes[1],
                lenBytes[0],

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                plcIPcode,//目标(PLC)IP地址的末位

                0x00,//目标单位地址
                0x00,//源网络地址
                pcIPCode,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                0x01,
                0x02,

                (byte)area,

                wordAddrBytes[1],
                 wordAddrBytes[0],

                 bitAddr,

                 countBytes[1],//个数
                 countBytes[0],
                #endregion
            ];

            #region 组装参数报文
            foreach (bool curShort in bools)
            {
                byte val = curShort ? (byte)0x01 : (byte)0x00;
                writeBytes.Add(val);
            }
            #endregion

            byte[] recByte = SendAndRec(writeBytes.ToArray());
        }

        /// <summary>
        /// 数据填充
        /// </summary>
        /// <param name="area"></param>
        /// <param name="wordAddr"></param>
        /// <param name="count">填充个数</param>
        /// <param name="fillVal">填充值</param>
        public void DataFill(Areas area, short wordAddr, short count, short fillVal)
        {
            #region 数据验证
            DataType dataType = GetDataType(area);
            if (dataType != DataType.Word)
            {
                throw new Exception("数据填充只支持word操作");
            }
            #endregion

            //word地址
            byte[] wordAddrBytes = BitConverter.GetBytes(wordAddr);

            //个数
            byte[] countBytes = BitConverter.GetBytes(count);

            //填充的值
            byte[] fillValBytes = BitConverter.GetBytes(fillVal);

            if (socket == null || !socket.Connected)
            {
                throw new Exception("请先打开");
            }

            List<byte> fillBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x1C,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                plcIPcode,//目标(PLC)IP地址的末位

                0x00,//目标单位地址
                0x00,//源网络地址
                pcIPCode,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                0x01,
                0x03,

                (byte)area,

                wordAddrBytes[1],
                 wordAddrBytes[0],

                 0x00,

                 countBytes[1],//个数
                 countBytes[0],

                 fillValBytes[1],//填充的值
                 fillValBytes[0]
                #endregion
            ];

            byte[] recByte = SendAndRec(fillBytes.ToArray());
        }

        /// <summary>
        /// 数据转移
        /// </summary>
        /// <param name="sourceArea">源存储区</param>
        /// <param name="sourceWordAddr">源word地址</param>
        /// <param name="sourceArea">目标存储区</param>
        /// <param name="targetWordAddr">目标word地址</param>
        /// <param name="count">转移个数</param>
        public void DataTransfer(Areas sourceArea, short sourceWordAddr, Areas targetArea, short targetWordAddr, short count)
        {
            #region 数据验证
            DataType sourceDataType = GetDataType(sourceArea);
            if (sourceDataType != DataType.Word)
            {
                throw new Exception("数据填充只支持word操作");
            }

            DataType targetDataType = GetDataType(targetArea);
            if (targetDataType != DataType.Word)
            {
                throw new Exception("数据填充只支持word操作");
            }
            #endregion

            //源word地址
            byte[] sourceWordAddrBytes = BitConverter.GetBytes(sourceWordAddr);

            //目标word地址
            byte[] targetWordAddrBytes = BitConverter.GetBytes(targetWordAddr);

            //个数
            byte[] countBytes = BitConverter.GetBytes(count);


            if (socket == null || !socket.Connected)
            {
                throw new Exception("请先打开");
            }

            List<byte> tranferBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x1E,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                plcIPcode,//目标(PLC)IP地址的末位

                0x00,//目标单位地址
                0x00,//源网络地址
                pcIPCode,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                0x01,
                0x05,

                (byte)sourceArea,

                sourceWordAddrBytes[1],
                 sourceWordAddrBytes[0],
                 0x00,

                  (byte)targetArea,
                 targetWordAddrBytes[1],
                 targetWordAddrBytes[0],
                 0x00,

                 countBytes[1],//填充的值
                 countBytes[0]
                #endregion
            ];

            byte[] recByte = SendAndRec(tranferBytes.ToArray());
        }

        /// <summary>
        /// 读取时钟
        /// </summary>
        /// <returns></returns>
        public DateTime GetClock()
        {
            //从D5开始写2个word 100、101
            byte[] getClockBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x14,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                  0x07,//命令码
                  0x01,
	           #endregion
            ];

            byte[] recByte = SendAndRec(getClockBytes.ToArray());

            return Convert.ToDateTime($"20{recByte[0].ToString("X2")}-{recByte[1].ToString("X2")}-{recByte[2].ToString("X2")} {recByte[3].ToString("X2")}:{recByte[4].ToString("X2")}:{recByte[5].ToString("X2")}");
        }

        /// <summary>
        /// 设置时钟
        /// </summary>
        /// <param name="dt">时间</param>
        public void SetClock(DateTime dt)
        {
            //从D5开始写2个word 100、101
            byte yearByte = Convert.ToByte(dt.Year.ToString().Substring(2, 2), 16);
            byte monthByte = Convert.ToByte(dt.Month.ToString(), 16);
            byte dayByte = Convert.ToByte(dt.Day.ToString(), 16);
            byte hourByte = Convert.ToByte(dt.Hour.ToString(), 16);
            byte minByte = Convert.ToByte(dt.Minute.ToString(), 16);
            byte secByte = Convert.ToByte(dt.Second.ToString(), 16);

            byte[] getClockBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x1A,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                  0x07,//命令码
                  0x02,
                  //2026-01-01 13:10:59
                 yearByte,
                 monthByte,
                dayByte,
                hourByte,
                minByte,
                secByte,
	           #endregion
            ];

            byte[] recByte = SendAndRec(getClockBytes.ToArray());
        }

        /// <summary>
        /// 启动PLC
        /// </summary>
        /// <param name="runMode">启动模式</param>
        public void PLCRun(RunMode runMode)
        {
            byte[] runBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x17,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                  0x04,//命令码
                  0x01,
                  0xFF,
                  0xFF,
                  (byte)runMode
	           #endregion
            ];

            byte[] recByte = SendAndRec(runBytes);
        }

        public void PLCStop()
        {
            //从D5开始写2个word 100、101
            byte[] stopBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度
                0x00,
                0x00,
                0x00,
                0x16,

                //功能码
                0x00,
                0x00,
                0x00,
                0x02,

                 //错误码
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region FINS Header
                0x80,//ICF
                0x00,//预留
                0x02,//网关数量 固定
                0x00,//目标网络地址
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                  0x04,//命令码
                  0x02,
                  0xFF,
                  0xFF,
	           #endregion
            ];

            SendAndRec(stopBytes);
        }

        /// <summary>
        /// 发送并返回数据字节
        /// </summary>
        /// <param name="sendBytes"></param>
        /// <returns></returns>
        private byte[] SendAndRec(byte[] sendBytes)
        {
            //1、发送数据
            socket.Send(sendBytes);
            //2、接收
            byte[] rev30Bytes = new byte[30];
            socket.Receive(rev30Bytes);

            //3、检查是否有错误
            string tcpHeadererrCode = rev30Bytes[12].ToString("X2") + rev30Bytes[13].ToString("X2") + rev30Bytes[14].ToString("X2") + rev30Bytes[15].ToString("X2");
            if (tcpHeadererrCode != "00000000")
            {
                if (ErrorDic.FinsTcpHeaderErrors.ContainsKey(tcpHeadererrCode))
                {
                    throw new Exception(ErrorDic.FinsTcpHeaderErrors[tcpHeadererrCode]);
                }
                else
                {
                    throw new Exception("未知错误");
                }
            }

            string cmmCode = rev30Bytes[28].ToString("X2") + rev30Bytes[29].ToString("X2");
            if (cmmCode != "0000")
            {
                if (ErrorDic.CommandErrors.ContainsKey(cmmCode))
                {
                    throw new Exception(ErrorDic.CommandErrors[cmmCode]);
                }
                else
                {
                    throw new Exception("未知错误");
                }
            }

            //4、取出数据
            byte[] lenBytes = rev30Bytes.Skip(4).Take(4).Reverse().ToArray();
            int len = BitConverter.ToInt32(lenBytes);
            if (len == 22)
            {
                return [];
            }
            else
            {
                byte[] rstBytes = new byte[len - 22];
                socket.Receive(rstBytes);
                return rstBytes;
            }
        }

        /// <summary>
        /// 根据存储区确定数据类型(word、bit)
        /// </summary>
        /// <param name="area"></param>
        /// <returns></returns>
        private DataType GetDataType(Areas area)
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
                    //....自行补充
            }
        }

    }
}
