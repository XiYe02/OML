using FinsTcp.Study.Lib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FinsTcp.Study
{
    /// <summary>
    /// TestLib.xaml 的交互逻辑
    /// </summary>
    public partial class TestLib : Window
    {
        private FinsTcpLib finsTcpLib;
        public TestLib()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 打开
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnConn_Click(object sender, RoutedEventArgs e)
        {
            finsTcpLib = new FinsTcpLib();
            finsTcpLib.Open("127.0.0.1", 9600, 3000);
        }

        /// <summary>
        /// 关闭
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                finsTcpLib.Close();
            }
        }

        /// <summary>
        /// 单地址连续读word
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRead_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                //short[] shorts=   finsTcpLib.ReadShort( Lib.Common.Areas.DWord,5,2);
                bool[] shorts = finsTcpLib.ReadBool(Lib.Common.Areas.CIOBit, 5, 1, 2);
            }
        }

        /// <summary>
        /// 多地址非连续读
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnMultiRead_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                //D5
                MultiReadParas multiReadParas1 = new MultiReadParas { Area = Lib.Common.Areas.DWord, WordAddr = 5, BitAddr = 0 };

                //CIO 1.5
                MultiReadParas multiReadParas2 = new MultiReadParas { Area = Lib.Common.Areas.CIOBit, WordAddr = 1, BitAddr = 5 };

                //D5
                MultiReadParas multiReadParas3 = new MultiReadParas { Area = Lib.Common.Areas.DWord, WordAddr = 6, BitAddr = 0 };
                finsTcpLib.MultiRead(multiReadParas1, multiReadParas2, multiReadParas3);
            }
        }

        /// <summary>
        /// 写
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnWrite_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                //finsTcpLib.WriteShort( Lib.Common.Areas.DWord, 1, [111,222,333]);

                finsTcpLib.WriteBool(Lib.Common.Areas.CIOBit, 1, 5, [true, true, true]);
            }
        }

        /// <summary>
        /// 数据填充
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnFill_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                //D5-D8  123
                finsTcpLib.DataFill(Lib.Common.Areas.DWord, 5, 4, 123);
            }
        }

        /// <summary>
        /// 数据转移
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnTransfer_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                //D6   转移3个到D10
                finsTcpLib.DataTransfer(Lib.Common.Areas.DWord, 6, Lib.Common.Areas.DWord, 10, 3);
            }
        }

        /// <summary>
        /// 获取时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnGetClock_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {

                DateTime dt = finsTcpLib.GetClock();
            }
        }

        /// <summary>
        /// 设置时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSetClock_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                finsTcpLib.SetClock(Convert.ToDateTime("2027-1-1 13:59:20"));
            }
        }

        /// <summary>
        /// PLC启动
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                finsTcpLib.PLCRun( Lib.Common.RunMode.Normal);
            }
        }

        /// <summary>
        /// 停止plc
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null)
            {
                finsTcpLib.PLCStop();
            }
        }
    }
}
