using OmronFinsTCP.Net;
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

namespace FinsTcp.Study
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        Socket socket = new Socket(SocketType.Stream, ProtocolType.Tcp);
        public MainWindow()
        {
            InitializeComponent();

            //1、三次握手
            //2、连接（交换数据和确认）
            //3、读写(先不讲)

            //EtherNetPLC etherNetPLC = new EtherNetPLC();
            //etherNetPLC.Link("127.0.0.1", 9600, 1000);
        }

        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnConn_Click(object sender, RoutedEventArgs e)
        {
            Connect();
        }

        /// <summary>
        /// 连接
        /// </summary>
        private void Connect()
        {
            socket.Connect(IPAddress.Parse("127.0.0.1"), 9600);//三次握手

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
                64,
                ];

            socket.Send(connBytes);
        }

        /// <summary>
        /// 单地址连续读
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRead_Click(object sender, RoutedEventArgs e)
        {
            Connect();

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
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region command
                //读 d5 word
                0x01,
                0x01,

                ////读 d5 word
                //0x82,//D word  

                //0x00,//word地址  
                //0x05,
                 //0x00,//bit地址。word操作，bit地址无效
                
                
                //CIO 1.5 1.6  bit
                0x30,

                0x00,//word地址 
                0x01,

                0x05,//bit地址

                0x00,//读取个数
                0x02

	            #endregion
            ];

            socket.Send(readBytes);
        }

        /// <summary>
        /// 多地址非连续读
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnMultiRead_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //1、读D5 word
            //2、读CIO 1.5 bit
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
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                    0x01,//命令码
                    0x04,

                  //1、读D5 word
                  0x82,//word地址
                  0x00,
                  0x05,
                  0x00,//bit地址

                  //2、读CIO 1.5 bit
                  0x30,
                  0x00,
                  0x01,
                  0x05,
	           #endregion
            ];

            socket.Send(readBytes);
        }

        /// <summary>
        /// 写
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnWrite_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //从D5开始写2个word 100、101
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
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                  0x01,//命令码
                  0x02,
                 
                  0x82,//word地址
                 
                  0x00,
                  0x05,
                  0x00,

                  0x00,
                  0x02,

                  0x00,
                  0x64,

                  0x00,
                  0x65,
	           #endregion
            ];

            socket.Send(readBytes);
        }

        /// <summary>
        /// 数据填充
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnFill_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //从D5开始写2个word 100、101
            byte[] readBytes = [
                #region FINSTCP Header
              //FINS
              0x46,
                0x49,
                0x4E,
                0x53,

                //该字节之后所有的字节长度   ???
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
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                  0x01,//命令码
                  0x03,

                  0x82,//word地址
                 
                  //从D5开始填充200，填3个  D5-D7
                  0x00,
                  0x05,
                  0x00,

                  0x00,
                  0x03,

                  0x00,
                  0xC8,
	           #endregion
            ];

            socket.Send(readBytes);
        }

        /// <summary>
        /// 数据转移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnTransfer_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //从D5开始写2个word 100、101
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
                0x01,//目标(PLC)IP地址的末位
                0x00,//目标单位地址
                0x00,//源网络地址
                0x02,//源IP地址末位
                0x00,//源单位地址
                0x00,//SID 
                #endregion

                #region Command
                  0x01,//命令码
                  0x05,
                 
                  //从D5开始转移2个word到D8    D5、D6->D8、D9
                  0x82,//word地址
                  0x00,
                  0x05,
                  0x00,

                  0x82,//word地址
                  0x00,
                  0x08,
                  0x00,

                  0x00,//转移个数
                  0x02,
	           #endregion
            ];

            socket.Send(readBytes);
        }

        /// <summary>
        /// 读取时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGetClock_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //从D5开始写2个word 100、101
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

            socket.Send(readBytes);
        }

        /// <summary>
        /// 设置时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSetClock_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //从D5开始写2个word 100、101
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

                  //2026-01-28 18:30:50
                  0x26,
                  0x01,
                  0x28,
                  0x18,
                  0x30,
                  0x50
	           #endregion
            ];

            socket.Send(readBytes);
        }

        /// <summary>
        /// 启动PLC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //从D5开始写2个word 100、101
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
                  0x04
	           #endregion
            ];

            socket.Send(readBytes);
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            Connect();

            //从D5开始写2个word 100、101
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

            socket.Send(readBytes);
        }
    }
}