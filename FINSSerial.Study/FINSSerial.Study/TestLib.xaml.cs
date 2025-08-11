using FINSSerial.Study.Lib;
using FINSSerial.Study.Lib.Common;
using FINSSerial.Study.Lib.ParameterModels;
using System;
using System.Collections.Generic;
using System.Linq;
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

namespace FINSSerial.Study
{
    /// <summary>
    /// TestLib.xaml 的交互逻辑
    /// </summary>
    public partial class TestLib : Window
    {
        private FINSSerialLib FINSSerialLib;
        public TestLib()
        {
            InitializeComponent();
        }

        #region 串口打开 关闭
        private void btnOpen_Click(object sender, RoutedEventArgs e)
        {
            FINSSerialLib = new FINSSerialLib("COM1", 9600, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One);
            FINSSerialLib.Open();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            if (FINSSerialLib != null)
            {
                FINSSerialLib.Close();
            }
        }
        #endregion

        /// <summary>
        /// 单地址连续读测试
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRead_Click(object sender, RoutedEventArgs e)
        {
            if (FINSSerialLib != null)
            {
                //读D5
                //byte[] rst = FINSSerialLib.Read(0, Areas.DWord, 5, 0x00, 2);
                byte[] rst = FINSSerialLib.Read(0, Areas.CIOBit, 5, 0x00, 2);

                //short[] rst = FINSSerialLib.ReadShort(0, Areas.DWord, 5, 0x00, 2);

                //bool[] rst = FINSSerialLib.ReadBool(0, Areas.CIOBit, 5, 0x00, 2);
            }
        }

        private void btnMultiRead_Click(object sender, RoutedEventArgs e)
        {
            if (FINSSerialLib != null)
            {

                //读D5 word
                MultiReadPara readPara1 = new MultiReadPara { Area = Areas.DWord, WordAddr = 5, BitAddr = 0 };
                //读CIO2.1 bit
                MultiReadPara readPara2 = new MultiReadPara { Area = Areas.CIOBit, WordAddr = 2, BitAddr = 1 };

                //读CIO3.1 bit
                MultiReadPara readPara4 = new MultiReadPara { Area = Areas.CIOBit, WordAddr = 3, BitAddr = 1 };

                //读D6 word
                MultiReadPara readPara3 = new MultiReadPara { Area = Areas.DWord, WordAddr = 6, BitAddr = 1 };
                FINSSerialLib.MultiRead(0, readPara1, readPara2, readPara4, readPara3);
            }
        }

        private void btnWrite_Click(object sender, RoutedEventArgs e)
        {
            //写d5 100
            short val = 100;
            byte[] valBytes = BitConverter.GetBytes(val).Reverse().ToArray();

            short val1 = 101;
            byte[] valBytes1 = BitConverter.GetBytes(val1).Reverse().ToArray();
            if (FINSSerialLib != null)
            {
                //FINSSerialLib.Write(0, Areas.DWord, 5, 1, 2, [valBytes[0],valBytes[1], valBytes1[0], valBytes1[1],0x00]);
                //FINSSerialLib.Write(0, Areas.DBit, 3, 4, 2, [0x01]);//d3.4  3.5

                //FINSSerialLib.WriteShort(0, Areas.DWord, 5, 1, [123,456,789,111]);//D5 D6 D7 D8
                FINSSerialLib.WriteBool(0, Areas.CIOBit, 6, 1, [true, false, true, true]);//6.1 6.2 6.3 6.4
                MessageBox.Show("操作成功");
            }
        }

        /// <summary>
        /// 读取时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReadClock_Click(object sender, RoutedEventArgs e)
        {
            if (FINSSerialLib != null)
            {
                DateTime dt = FINSSerialLib.ReadClock(0);
            }
        }

        /// <summary>
        /// 设置时钟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSetClock_Click(object sender, RoutedEventArgs e)
        {
            if (FINSSerialLib != null)
            {
                FINSSerialLib.WriteClock(0, DateTime.Parse("2026-1-1"));
                MessageBox.Show("操作成功");
            }
        }

        private void btnRun_Click(object sender, RoutedEventArgs e)
        {
            if (FINSSerialLib != null)
            {
                FINSSerialLib.PLCRun(0, RunModel.Normal);
            }
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            if (FINSSerialLib != null)
            {
                FINSSerialLib.PLCStop(0);
            }
        }
    }
}
