using System.Configuration;
using System.IO.Ports;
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

namespace FINSSerial.Study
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
        /// 单地址连续读 （与三菱mc 成批读一样）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRead_Click(object sender, RoutedEventArgs e)
        {
            //打开串口
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM1";
            serialPort.BaudRate = 9600;//波特率
            serialPort.Parity = Parity.None;//校验
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;

            serialPort.Open();

            //读D1 word
            int unit = 0;//目标单元号
            short wordAddress = 1;//字地址
            byte bitAddrss = 0x05;//bit地址  如果是字操作，bit地址定义无效
            short count = 2;//读取个数

            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header

            //读D1 word
            strCmd += $"010182{wordAddress.ToString("X4")}{bitAddrss.ToString("X2")}{count.ToString("X4")}";//fins command

            //读D1.5 bit
            //strCmd += $"010102{wordAddress.ToString("X4")}{bitAddrss.ToString("X2")}{count.ToString("X4")}";//fins command
            string fcs = FCS(strCmd);

            strCmd += fcs;//校验位

            //结束
            strCmd += "*\r";

            //将字符串转成byte[]
            byte[] readBytes = Encoding.ASCII.GetBytes(strCmd);
            serialPort.Write(readBytes, 0, readBytes.Length);//发送

            //接收
            byte[] respBytes = new byte[serialPort.BytesToRead];//丢包。封装的时候解决
            //byte[]  ASCII字节数组
            serialPort.Read(respBytes, 0, respBytes.Length);
            //byte[]转成字符串
            string rstStr = Encoding.ASCII.GetString(respBytes);//"007B"
                                                                //byte[] 16进制byte[]  [0x00,0x7B] 
                                                                //byte[] hBytes = Convert.FromHexString(rstStr.Substring(23, 4)).Reverse().ToArray();//fins 大端

            //short s = BitConverter.ToInt16(hBytes);//BitConverter 小端
        }

        /// <summary>
        /// 写
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnWrite_Click(object sender, RoutedEventArgs e)
        {
            //打开串口
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM1";
            serialPort.BaudRate = 9600;//波特率
            serialPort.Parity = Parity.None;//校验
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;

            serialPort.Open();

            //写 从D5开始写一个 123 "007B"
            //写 从D5开始写两个word 456 789 "007B"

            //写 从D7.1写一个true 0x01
            //写CIO1 123 word
            int unit = 0;//目标单元号
            short wordAddress = 2;//字地址
            byte bitAddrss = 0x01;//bit地址  如果是字操作，bit地址定义无效
            short count = 1;//写个数

            short val1 = 456;//写入的值
            //short val2 = 789;//写入的值
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header

            //command
            //strCmd += $"010282{wordAddress.ToString("X4")}{bitAddrss.ToString("X2")}{count.ToString("X4")}{val1.ToString("X4")}{val2.ToString("X4")}";

            //写 从D7.1写一个true 0x01
            //strCmd += $"010202{wordAddress.ToString("X4")}{bitAddrss.ToString("X2")}{count.ToString("X4")}0101";

            //写CIO1 456 word
            //strCmd += $"0102B0{wordAddress.ToString("X4")}{bitAddrss.ToString("X2")}{count.ToString("X4")}{val1.ToString("X4")}";

            //写CIO2.1 bit true
            strCmd += $"010230{wordAddress.ToString("X4")}{bitAddrss.ToString("X2")}{count.ToString("X4")}01";

            //校验
            string fcs = FCS(strCmd);

            strCmd += fcs;//校验位

            //结束
            strCmd += "*\r";

            //转成ASCII byte[]
            byte[] writeBytes = Encoding.ASCII.GetBytes(strCmd);
            serialPort.Write(writeBytes, 0, writeBytes.Length);

            //接收
            byte[] respBytes = new byte[serialPort.BytesToRead];
            serialPort.Read(respBytes, 0, respBytes.Length);
            string rstStr = Encoding.ASCII.GetString(respBytes);
        }

        /// <summary>
        ///  //多地址非连续读(与三菱mc 随机读一样)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnMultiRead_Click(object sender, RoutedEventArgs e)
        {

            //1、读D5 word 只能读一个word
            //2、读CIO 5.1 bit 只能读一个bit

            //打开串口
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM1";
            serialPort.BaudRate = 9600;//波特率
            serialPort.Parity = Parity.None;//校验
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;

            serialPort.Open();

            int unit = 0;//目标单元号
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header

            //command
            strCmd += "0104";

            strCmd += "82000500";//1、读D5 word 只能读一个word。word操作，bit地址无效

            strCmd += "30000501";//2、读CIO 5.1 bit 只能读一个bit 

            //校验
            string fcs = FCS(strCmd);

            strCmd += fcs;//校验位

            //结束
            strCmd += "*\r";

            //转成ASCII byte[]
            byte[] writeBytes = Encoding.ASCII.GetBytes(strCmd);
            serialPort.Write(writeBytes, 0, writeBytes.Length);

            //接收
            byte[] respBytes = new byte[serialPort.BytesToRead];
            serialPort.Read(respBytes, 0, respBytes.Length);
            string rstStr = Encoding.ASCII.GetString(respBytes);
        }

        /// <summary>
        /// 读取时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReadClock_Click(object sender, RoutedEventArgs e)
        {
            //打开串口
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM1";
            serialPort.BaudRate = 9600;//波特率
            serialPort.Parity = Parity.None;//校验
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;

            serialPort.Open();

            int unit = 0;//目标单元号
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0701";//command

            //校验
            string fcs = FCS(strCmd);

            strCmd += fcs;//校验位

            //结束
            strCmd += "*\r";

            //转成ASCII byte[]
            byte[] writeBytes = Encoding.ASCII.GetBytes(strCmd);
            serialPort.Write(writeBytes, 0, writeBytes.Length);

            //接收
            byte[] respBytes = new byte[serialPort.BytesToRead];
            serialPort.Read(respBytes, 0, respBytes.Length);
            string rstStr = Encoding.ASCII.GetString(respBytes);
        }

        /// <summary>
        /// 设置时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSetClock_Click(object sender, RoutedEventArgs e)
        {
            //打开串口
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM1";
            serialPort.BaudRate = 9600;//波特率
            serialPort.Parity = Parity.None;//校验
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;

            serialPort.Open();

            int unit = 0;//目标单元号
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0702";//command

            strCmd += "2608011259";//设置的时间 秒、毫秒可以不写
            //校验
            string fcs = FCS(strCmd);

            strCmd += fcs;//校验位

            //结束
            strCmd += "*\r";

            //转成ASCII byte[]
            byte[] writeBytes = Encoding.ASCII.GetBytes(strCmd);
            serialPort.Write(writeBytes, 0, writeBytes.Length);

            //接收
            byte[] respBytes = new byte[serialPort.BytesToRead];
            serialPort.Read(respBytes, 0, respBytes.Length);
            string rstStr = Encoding.ASCII.GetString(respBytes);
        } 
        
        /// <summary>
        /// 启动PLC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            //打开串口
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM1";
            serialPort.BaudRate = 9600;//波特率
            serialPort.Parity = Parity.None;//校验
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;

            serialPort.Open();

            int unit = 0;//目标单元号
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0401FFFF04";

            //校验
            string fcs = FCS(strCmd);

            strCmd += fcs;//校验位

            //结束
            strCmd += "*\r";

            //转成ASCII byte[]
            byte[] writeBytes = Encoding.ASCII.GetBytes(strCmd);
            serialPort.Write(writeBytes, 0, writeBytes.Length);

            //接收
            byte[] respBytes = new byte[serialPort.BytesToRead];
            serialPort.Read(respBytes, 0, respBytes.Length);
            string rstStr = Encoding.ASCII.GetString(respBytes);
        } 

        /// <summary>
        /// 停止PLC
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            //打开串口
            SerialPort serialPort = new SerialPort();
            serialPort.PortName = "COM1";
            serialPort.BaudRate = 9600;//波特率
            serialPort.Parity = Parity.None;//校验
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;

            serialPort.Open();

            int unit = 0;//目标单元号
            string strCmd = $"@{unit.ToString("00")}FA000000000";//host link header
            strCmd += "0402FFFF";

            //校验
            string fcs = FCS(strCmd);

            strCmd += fcs;//校验位

            //结束
            strCmd += "*\r";

            //转成ASCII byte[]
            byte[] writeBytes = Encoding.ASCII.GetBytes(strCmd);
            serialPort.Write(writeBytes, 0, writeBytes.Length);

            //接收
            byte[] respBytes = new byte[serialPort.BytesToRead];
            serialPort.Read(respBytes, 0, respBytes.Length);
            string rstStr = Encoding.ASCII.GetString(respBytes);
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

      
    }
};