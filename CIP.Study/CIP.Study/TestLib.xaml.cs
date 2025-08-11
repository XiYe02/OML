using CIP.Study.Lib;
using CIP.Study.Lib.Common;
using libplctag;
using libplctag.DataTypes;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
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

namespace CIP.Study
{
    /// <summary>
    /// TestLib.xaml 的交互逻辑
    /// </summary>
    public partial class TestLib : Window
    {
        private CIPLib CIPLib;
        public TestLib()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 连接
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReg_Click(object sender, RoutedEventArgs e)
        {
            CIPLib = new CIPLib();
            CIPLib.Open("192.168.174.131");
        }

        private void btnRead_Click(object sender, RoutedEventArgs e)
        {
            //if (CIPLib != null && CIPLib.IsConntected)
            //{
            //    //bool b=  CIPLib.ReadTagBool("ABCD");

            //    short b = CIPLib.ReadTagShort("ABCDE");
            //}

            //用第三方通信库
            var tag = new Tag<BoolPlcMapper, bool>();
            tag.Name = "ABCD";
            tag.Gateway = "192.168.174.131";//192.168.174.131:44818
            tag.Path = "1,0";
            tag.PlcType = PlcType.Omron;
            tag.Protocol = Protocol.ab_eip;
            tag.Timeout = new TimeSpan(0, 0, 1);

            tag.Initialize();
            var rst = tag.Read();
        }

        private void btnWrite_Click(object sender, RoutedEventArgs e)
        {
            //if (CIPLib != null && CIPLib.IsConntected)
            //{
            //    //CIPLib.WriteTag("ABCDE", DataType.WORD, [0x65,0x00]);
            //    //CIPLib.WriteTag("ABCD", DataType.BOOL, [0x01, 0x00]);

            //    //CIPLib.WriteTagShort("ABCDE", DataType.WORD, 400);
            //    CIPLib.WriteTagBool("ABCD", DataType.BOOL, true);
            //}


            //用第三方通信库
            var tag = new Tag<IntPlcMapper, short>();
            tag.Name = "ABCDE";
            tag.Gateway = "192.168.174.131";//192.168.174.131:44818
            tag.Path = "1,0";
            tag.PlcType = PlcType.Omron;
            tag.Protocol = Protocol.ab_eip;
            tag.Timeout = new TimeSpan(0, 0, 1);

            tag.Initialize();

            tag.Value = 2345;
            tag.Write();
        }
    }
}
