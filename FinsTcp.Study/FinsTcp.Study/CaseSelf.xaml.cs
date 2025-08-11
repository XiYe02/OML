using FinsTcp.Study.Lib;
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

namespace FinsTcp.Study
{
    /// <summary>
    /// CaseSelf.xaml 的交互逻辑
    /// </summary>
    public partial class CaseSelf : Window
    {
        private FinsTcpLib finsTcpLib;
        public CaseSelf()
        {
            InitializeComponent();

            Task.Run(async () =>
            {
                while (true)
                {
                    Dispatcher.Invoke(() =>
                    {
                        ReadCIO01();
                        ReadD115();
                        ReadD5();
                    });

                    await Task.Delay(1000);
                }
            });
        }

        #region 连接 断开
        private void btnConn_Click(object sender, RoutedEventArgs e)
        {
            finsTcpLib = new FinsTcpLib();
            finsTcpLib.Open(txtIP.Text, int.Parse(txtPort.Text));

            btnConn.Visibility = Visibility.Collapsed;//隐藏连接按钮
            btnDisConn.Visibility = Visibility.Visible;//显示断开按钮
        }
        private void btnDisConn_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null && finsTcpLib.IsConnected)
            {
                finsTcpLib.Close();

                btnConn.Visibility = Visibility.Visible;//显示连接按钮
                btnDisConn.Visibility = Visibility.Collapsed;//隐藏断开按钮
            }
        }
        #endregion

        #region CIO 0.1 操作
        /// <summary>
        /// 读CIO 0.1
        /// </summary>
        private void ReadCIO01()
        {
            if (finsTcpLib != null && finsTcpLib.IsConnected)
            {
                bool[] rstBools = finsTcpLib.ReadBool(Lib.Common.Areas.CIOBit, 0, 1, 1);
                cbCIO.IsChecked = rstBools[0];
            }
        }
        /// <summary>
        /// 写 CIO 0.1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbCIO_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null && finsTcpLib.IsConnected)
            {
                bool status = (cbCIO.IsChecked != null && (bool)cbCIO.IsChecked);
                finsTcpLib.WriteBool(Lib.Common.Areas.CIOBit, 0, 1, [status]);
            }
        }
        #endregion

        #region D1.15 操作
        /// <summary>
        /// 读D1.15
        /// </summary>
        private void ReadD115()
        {
            if (finsTcpLib != null && finsTcpLib.IsConnected)
            {
                bool[] rstBools = finsTcpLib.ReadBool(Lib.Common.Areas.DBit, 1, 15, 1);
                cbD.IsChecked = rstBools[0];
            }
        }

        /// <summary>
        /// 写D 1.15
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbD_Click(object sender, RoutedEventArgs e)
        {
            if (finsTcpLib != null && finsTcpLib.IsConnected)
            {
                bool status = (cbD.IsChecked != null && (bool)cbD.IsChecked);
                finsTcpLib.WriteBool(Lib.Common.Areas.DBit, 1, 15, [status]);
            }
        }
        #endregion

        #region D5 操作
        private void ReadD5()
        {
            if (finsTcpLib != null && finsTcpLib.IsConnected)
            {
                short[] shorts = finsTcpLib.ReadShort(Lib.Common.Areas.DWord, 5, 1);
                txtD5.Text = shorts[0].ToString();
            }
        }

        private void txtD5_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtD5.Text != "")
            {
                if (finsTcpLib != null && finsTcpLib.IsConnected)
                {
                    short val = short.Parse(txtD5.Text);
                    finsTcpLib.WriteShort(Lib.Common.Areas.DWord, 5,  [val]);
                }
            }
        }
        #endregion

    }
}
