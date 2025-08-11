using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CIP.Study
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 注册会话
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReg_Click(object sender, RoutedEventArgs e)
        {
            Socket socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            socket.Connect(IPAddress.Parse("192.168.174.131"), 44818);

            string addMsg = "iloveyou";//附加信息 8个
            byte[] msgBytes = Encoding.ASCII.GetBytes(addMsg);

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

            socket.Send(regBytes);

            byte[] recBytes = new byte[28];
            socket.Receive(recBytes);

            byte[] sessBytes = recBytes.Skip(4).Take(4).ToArray();
        }

        /// <summary>
        /// 读标签值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRead_Click(object sender, RoutedEventArgs e)
        {
            //CIP 是小端
            Socket socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            socket.Connect(IPAddress.Parse("192.168.174.131"), 44818);

            string addMsg = "iloveyou";//附加信息 8个
            byte[] msgBytes = Encoding.ASCII.GetBytes(addMsg);

            #region 注册会话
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

            socket.Send(regBytes);

            byte[] recBytes = new byte[28];
            socket.Receive(recBytes);

            //session码
            byte[] sessionBytes = recBytes.Skip(4).Take(4).ToArray();
            #endregion

            #region 读标签
            //需求 读ABCEDE标签值
            byte[] readBytes = [
                #region Header
               //命令码
                0x6F,
                0x00,

                //command 字节数  计算？？？？？？？？？？？？？？？？？？？
                0x2A,
                0x00,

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

                    0x1A,//往后所有字节个数。？？？？？？？？？？？？？？？？？？？？？？？？？？？ 
                    0x00,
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

                    0x0C, //从服务标识到服务命令的长度 ？？？？？？？？？？？？？？？？？？？？？？？？？
                    0x00,

                    0x4C,//服务标识

                    0x04,//从下个字节到标签完的word数  字节数/2 ???????????????????????????????

                    0x91,

                    0x05,//实际标签的字节数？？？？？？？？？？？？？？？？？？？？？？？？？

                    //标签字节  ABCDE  。如果是奇数个，就要补充0x00  ???????????????????????????????
                    0x41,
                    0x42,
                    0x43,
                    0x44,
                    0x45,
                    0x00,

                    0x01, 
                    0x00,

                    0x01,
                    0x00,

                    0x01,
                    0x00,
	                #endregion
                #endregion
            ];

            socket.Send(readBytes);

            byte[] recReadBytes = new byte[1024];
            socket.Receive(recReadBytes);
            #endregion
        }

        /// <summary>
        /// 写标签值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnWrite_Click(object sender, RoutedEventArgs e)
        {
            //CIP 是小端
            Socket socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
            socket.Connect(IPAddress.Parse("192.168.174.131"), 44818);

            string addMsg = "iloveyou";//附加信息 8个
            byte[] msgBytes = Encoding.ASCII.GetBytes(addMsg);

            #region 注册会话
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

            socket.Send(regBytes);

            byte[] recBytes = new byte[28];
            socket.Receive(recBytes);

            //session码
            byte[] sessionBytes = recBytes.Skip(4).Take(4).ToArray();
            #endregion

            #region 写标签
            //需求 写ABCEDE标签值 100 （0x64）
            byte[] writeBytes = [
                #region Header
               //命令码
                0x6F,
                0x00,

                //command 字节数  计算？？？？？？？？？？？？？？？？？？？
                0x2E,
                0x00,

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

                    0x1E,//往后所有字节个数。？？？？？？？？？？？？？？？？？？？？？？？？？？？ 
                    0x00,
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

                    0x10, //从服务标识到服务命令的长度 ？？？？？？？？？？？？？？？？？？？？？？？？？
                    0x00,

                    0x4D,//服务标识

                    0x04,//从下个字节到标签完的word数  字节数/2 ???????????????????????????????

                    0x91,

                    0x05,//实际标签的字节数？？？？？？？？？？？？？？？？？？？？？？？？？

                    //标签字节  ABCDE  。如果是奇数个，就要补充0x00  ???????????????????????????????
                    0x41,
                    0x42,
                    0x43,
                    0x44,
                    0x45,
                    0x00,

                    //数据类型
                    0xD2,//??????????????????????????????????????????
                    0x00,

                    0x01,//写入数量
                    0x00,

                    0x64,//值
                    0x00,

                    0x01,
                    0x00,

                    0x01,
                    0x00,
	                #endregion
                #endregion
            ];

            socket.Send(writeBytes);

            byte[] recWriteBytes = new byte[1024];
            socket.Receive(recWriteBytes);
            #endregion
        }
    }
}