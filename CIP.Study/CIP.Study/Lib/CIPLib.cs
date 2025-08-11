using CIP.Study.Lib.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace CIP.Study.Lib
{
    /// <summary>
    /// CIP通信协议封装
    /// </summary>
    public class CIPLib
    {
        private byte[] msgBytes = Encoding.ASCII.GetBytes("iloveyou");//附加信息。一定是8个字节

        private Socket _socket;

        private byte[] sessionBytes = new byte[4];//session handle

        public bool IsConntected = false;//是否连接

        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <param name="timeout"></param>
        public void Open(string ip, int port = 44818, int timeout = 1000)
        {
            _socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            _socket.ReceiveTimeout = timeout;
            _socket.Connect(IPAddress.Parse(ip), port);

            //会话注册
            //CIP 是小端
            byte[] regBytes = [
                #region Header
                //命令码
                0x65,
                0x00,

                //command 字节数
                0x04,
                0x00,

                //session
                0x00,
                0x00,
                0x00,
                0x00,

                //状态码
                0x00,
                0x00,
                0x00,
                0x00,

                //附加信息 8个字节
                msgBytes[0],
                msgBytes[1],
                msgBytes[2],
                msgBytes[3],
                msgBytes[4],
                msgBytes[5],
                msgBytes[6],
                msgBytes[7],

                //未启用 默认
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region command
               //协议版本
                0x01,
                0x00,

                //没有特定用法
                0x00,
                0x00,
	            #endregion
            ];

            //1、发送 接收
            _socket.Send(regBytes);
            byte[] recBytes = new byte[28];//接收byte[]
            _socket.Receive(recBytes);

            //2、验证
            //byte[] headerErrorBytes = recBytes.Skip(8).Take(4).ToArray();
            //string headerErrorCode = headerErrorBytes[3].ToString("X2") + headerErrorBytes[2].ToString("X2") + headerErrorBytes[1].ToString("X2") + headerErrorBytes[0].ToString("X2");

            byte[] headerErrorBytes = recBytes.Skip(8).Take(4).Reverse().ToArray();
            string headerErrorCode = string.Join("", headerErrorBytes.Select(t => t.ToString("X2")));
            if (headerErrorCode != "00000000")
            {
                if (ErrorDic.HeaderErrors.ContainsKey(headerErrorCode))
                {
                    throw new Exception(ErrorDic.HeaderErrors[headerErrorCode]);
                }
                else
                {
                    throw new Exception("未知错误");
                }
            }

            //3、解析
            sessionBytes = recBytes.Skip(4).Take(4).ToArray();
            IsConntected = true;
        }

        /// <summary>
        /// 关闭
        /// </summary>
        public void Close()
        {
            if (_socket != null && _socket.Connected)
            {
                _socket.Close();
                IsConntected = false;
            }
        }

        /// <summary>
        /// 读标签
        /// </summary>
        /// <param name="tagName">标签名</param>
        /// <returns>数据字节(包括数据类型)</returns>
        public byte[] ReadTag(string tagName)
        {
            if (_socket == null || !IsConntected)
            {
                throw new Exception("未连接");
            }

            byte[] tagBytes = Encoding.ASCII.GetBytes(tagName);//标签字节

            //command长度
            short cmmLen = (short)(36 + tagBytes.Length + (tagBytes.Length % 2));
            byte[] cmmLenBytes = BitConverter.GetBytes(cmmLen);

            short cmmDataItemLen = (short)(cmmLen - 16);//item往后所有字节个数。
            byte[] cmmDataItemLenBytes = BitConverter.GetBytes(cmmDataItemLen);

            //从服务标识到服务命令的长度 ？？？？？？？？？？？？？？？？？？？？？？？？？
            short serviceToCmmLen = (short)(6 + tagBytes.Length + (tagBytes.Length % 2));
            byte[] serviceToCmmLenBytes = BitConverter.GetBytes(serviceToCmmLen);

            //从下个字节(第52个)到标签完的word数  字节数/2 ???????????????????????????????
            byte from52ToTagEnd = (byte)(1 + (tagBytes.Length + (tagBytes.Length % 2)) / 2);
           

            List<byte> readBytes = [
                #region Header
                   //命令码
                   0x6F,
                0x00,

                //command 字节数  计算？？？？？？？？？？？？？？？？？？？
                cmmLenBytes[0],
                cmmLenBytes[1],

                //session
                sessionBytes[0],
                sessionBytes[1],
                sessionBytes[2],
                sessionBytes[3],

                //状态码
                0x00,
                0x00,
                0x00,
                0x00,

                //附加信息 8个字节
                msgBytes[0],
                msgBytes[1],
                msgBytes[2],
                msgBytes[3],
                msgBytes[4],
                msgBytes[5],
                msgBytes[6],
                msgBytes[7],

                //未启用 默认
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region command
                0x00,
                0x00,
                0x00,
                0x00,

                0x01,
                0x00,

                //Item个数  address item、data item
                0x02,
                0x00,

                    #region Address item
                    0x00,
                    0x00,

                    0x00,
                    0x00,
                    #endregion

                    #region data item
                    0xB2,
                    0x00,

                    cmmDataItemLenBytes[0],//往后所有字节个数。？？？？？？？？？？？？？？？？？？？？？？？？？？？ 
                    cmmDataItemLenBytes[1],
                    #endregion

                    #region CIP指令
                    0x52,
                    0x02,//请求路径大小

                    0x20,//类
                    0x06,
                    0x24,//实例
                    0x01,

                    0x0A, //默认超时时间
                    0x00,

                    serviceToCmmLenBytes[0],
                    serviceToCmmLenBytes[1],

                    0x4C,//服务标识

                    from52ToTagEnd,//从下个字节到标签完的word数  字节数/2 ???????????????????????????????

                    0x91,

                    (byte)tagBytes.Length,//实际标签的字节数？？？？？？？？？？？？？？？？？？？？？？？？？

                    ////标签字节  ABCDE  。如果是奇数个，就要补充0x00  ???????????????????????????????
                    //0x41,
                    //0x42,
                    //0x43,
                    //0x44,
                    //0x45,
                    //0x00,

                    //0x01,
                    //0x00,

                    //0x01,
                    //0x00,

                    //0x01,
                    //0x00,
	                #endregion
                #endregion
            ];

            readBytes.AddRange(tagBytes);//标签名字节
            if ((tagBytes.Length % 2) == 1)//长度位奇数要补充
            {
                readBytes.Add(0x00);
            }

            readBytes.AddRange([0x01, 0x00, 0x01, 0x00, 0x01, 0x00]);

            return SendAndReceive(readBytes.ToArray());
        }

        /// <summary>
        /// 读标签bool
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns>bool</returns>
        public bool ReadTagBool(string tagName)
        {
            byte[] recBytes = this.ReadTag(tagName);

            if (recBytes.Length != 4)
            {
                throw new Exception("数据错误");
            }

            if (recBytes[0] != 0xC1)
            {
                throw new Exception("数据类型错误");
            }

            return recBytes[2] == 0x01;
        }

        /// <summary>
        /// 读标签short
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns>bool</returns>
        public short ReadTagShort(string tagName)
        {
            byte[] recBytes = this.ReadTag(tagName);

            if (recBytes.Length != 4)
            {
                throw new Exception("数据错误");
            }

            if (recBytes[0] != 0xC3 && recBytes[0] != 0xD2)
            {
                throw new Exception("数据类型错误");
            }

            return BitConverter.ToInt16([recBytes[2], recBytes[3]]);
        }

        /// <summary>
        /// 写标签值
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="dataType">PLC数据类型</param>
        /// <param name="valBytes">要写入的byte数组</param>
        public void WriteTag(string tagName, DataType dataType, byte[] valBytes)
        {
            if (_socket == null || !IsConntected)
            {
                throw new Exception("未连接");
            }

            byte[] tagBytes = Encoding.ASCII.GetBytes(tagName);//标签字节

            //command长度
            short cmmLen = (short)(38 + tagBytes.Length+ tagBytes.Length%2 + valBytes.Length);
            byte[] cmmLenBytes=BitConverter.GetBytes(cmmLen);

            short cmmDataItemLen = (short)(cmmLen - 16);//item往后所有字节个数。
            byte[] cmmDataItemLenBytes = BitConverter.GetBytes(cmmDataItemLen);

            //从下个字节(第52个)到标签完的word数  字节数/2 ???????????????????????????????
            byte from52ToTagEnd = (byte)(1 + (tagBytes.Length + (tagBytes.Length % 2)) / 2);

            //从服务标识到数据的长度 ？？？？？？？？？？？？？？？？？？？？？？？？？
            short serviceToCmmLen = (short)(8 + tagBytes.Length + (tagBytes.Length % 2)+ valBytes.Length);
            byte[] serviceToCmmLenBytes = BitConverter.GetBytes(serviceToCmmLen);

           List< byte> writeBytes = [
                #region Header
               //命令码
               0x6F,
                0x00,

                //command 字节数  计算？？？？？？？？？？？？？？？？？？？
                cmmLenBytes[0],
                cmmLenBytes[1],

                //session
                sessionBytes[0],
                sessionBytes[1],
                sessionBytes[2],
                sessionBytes[3],

                //状态码
                0x00,
                0x00,
                0x00,
                0x00,

                //附加信息 8个字节
                msgBytes[0],
                msgBytes[1],
                msgBytes[2],
                msgBytes[3],
                msgBytes[4],
                msgBytes[5],
                msgBytes[6],
                msgBytes[7],

                //未启用 默认
                0x00,
                0x00,
                0x00,
                0x00,
                #endregion

                #region command
                0x00,
                0x00,
                0x00,
                0x00,

                0x01,
                0x00,

                //Item个数  address item、data item
                0x02,
                0x00,

                    #region Address item
                    0x00,
                    0x00,

                    0x00,
                    0x00,
                    #endregion

                    #region data item
                    0xB2,
                    0x00,

                    cmmDataItemLenBytes[0],//往后所有字节个数。？？？？？？？？？？？？？？？？？？？？？？？？？？？ 
                    cmmDataItemLenBytes[1],
                    #endregion

                    #region CIP指令
                    0x52,
                    0x02,//请求路径大小

                    0x20,//类
                    0x06,
                    0x24,//实例
                    0x01,

                    0x0A, //默认超时时间
                    0x00,

                    serviceToCmmLenBytes[0], //从服务标识到服务命令的长度 ？？？？？？？？？？？？？？？？？？？？？？？？？
                    serviceToCmmLenBytes[1],

                    0x4D,//服务标识

                    from52ToTagEnd,//从下个字节到标签完的word数  字节数/2 ???????????????????????????????

                    0x91,

                    (byte)tagBytes.Length,//实际标签的字节数？？？？？？？？？？？？？？？？？？？？？？？？？

                    ////标签字节  ABCDE  。如果是奇数个，就要补充0x00  ???????????????????????????????
                    //0x41,
                    //0x42,
                    //0x43,
                    //0x44,
                    //0x45,
                    //0x00,

                    ////数据类型
                    //(byte)dataType,//??????????????????????????????????????????
                    //0x00,

                    //0x01,//写入数量
                    //0x00,

                    //0x64,//值
                    //0x00,

                    //0x01,
                    //0x00,

                    //0x01,
                    //0x00,
	                #endregion
                #endregion
            ];

            writeBytes.AddRange(tagBytes);
            if (tagBytes.Length % 2 == 1)
            {
                writeBytes.Add(0x00);
            }

            writeBytes.AddRange([(byte)dataType,0x00,0x01,0x00]);
            writeBytes.AddRange(valBytes);
            writeBytes.AddRange([0x01,0x00, 0x01, 0x00]);

            SendAndReceive(writeBytes.ToArray());
        }

        /// <summary>
        /// 写short
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="dataType"></param>
        /// <param name="val"></param>
        /// <exception cref="Exception"></exception>
        public void WriteTagShort(string tagName, DataType dataType, short val)
        {
            if (_socket == null || !IsConntected)
            {
                throw new Exception("未连接");
            }

            byte[] valBytes=BitConverter.GetBytes(val);

            WriteTag(tagName,  dataType, valBytes);
        }

        /// <summary>
        /// 写bool
        /// </summary>
        /// <param name="tagName"></param>
        /// <param name="dataType"></param>
        /// <param name="val"></param>
        /// <exception cref="Exception"></exception>
        public void WriteTagBool(string tagName, DataType dataType, bool val)
        {
            if (_socket == null || !IsConntected)
            {
                throw new Exception("未连接");
            }

            byte[] valBytes = val?[0x01,0x00]: [0x00, 0x00];

            WriteTag(tagName, dataType, valBytes);
        }

        /// <summary>
        /// 发送和接收(含验证)
        /// </summary>
        /// <param name="sendBytes"></param>
        /// <returns>cip指令状态值后的数据(不包含状态值)</returns>
        private byte[] SendAndReceive(byte[] sendBytes)
        {
            _socket.Send(sendBytes);

            //先读取44个
            byte[] rec44Bytes = new byte[44];
            _socket.Receive(rec44Bytes);

            //验证
            byte[] headerErrorBytes = rec44Bytes.Skip(8).Take(4).Reverse().ToArray();
            string headerErrorCode = string.Join("", headerErrorBytes.Select(t => t.ToString("X2")));
            if (headerErrorCode != "00000000")
            {
                if (ErrorDic.HeaderErrors.ContainsKey(headerErrorCode))
                {
                    throw new Exception(ErrorDic.HeaderErrors[headerErrorCode]);
                }
                else
                {
                    throw new Exception("未知错误");
                }
            }

            string cmmErrorCode = rec44Bytes[43].ToString("X2") + rec44Bytes[42].ToString("X2");
            if (cmmErrorCode != "0000")
            {
                if (ErrorDic.CmmErrors.ContainsKey(cmmErrorCode))
                {
                    throw new Exception(ErrorDic.CmmErrors[cmmErrorCode]);
                }
                else
                {
                    throw new Exception("未知错误");
                }
            }

            //item项的后续字节数
            short len = BitConverter.ToInt16([rec44Bytes[38], rec44Bytes[39]]);
            if (len - 4 == 0)
            {
                return [];
            }
            else
            {
                byte[] dataBytes = new byte[len - 4];
                _socket.Receive(dataBytes);
                return dataBytes;
            }
        }
    }
}
