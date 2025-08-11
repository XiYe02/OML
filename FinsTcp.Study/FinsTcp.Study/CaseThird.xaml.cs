using OmronFinsTCP.Net;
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
    /// CaseThird.xaml 的交互逻辑
    /// </summary>
    public partial class CaseThird : Window
    {
        private EtherNetPLC plc;//第三方
        private bool IsConnected = false;//是否 默认没有连接

        public CaseThird()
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
            plc = new EtherNetPLC();
            short linkRst = plc.Link(txtIP.Text, short.Parse(txtPort.Text), 1000);
            if (linkRst != 0)
            {
                MessageBox.Show("连接失败");
            }
            else
            {
                IsConnected = true;
                btnConn.Visibility = Visibility.Collapsed;//隐藏连接按钮
                btnDisConn.Visibility = Visibility.Visible;//显示断开按钮
            }
        }
        private void btnDisConn_Click(object sender, RoutedEventArgs e)
        {
            if (plc != null && IsConnected)
            {
                short closeRst = plc.Close();

                if (closeRst != 0)
                {
                    MessageBox.Show("断开失败");
                }
                else
                {
                    IsConnected = false;
                    btnConn.Visibility = Visibility.Visible;//显示连接按钮
                    btnDisConn.Visibility = Visibility.Collapsed;//隐藏断开按钮
                }

            }
        }
        #endregion

        #region CIO 0.1 操作
        /// <summary>
        /// 读CIO 0.1
        /// </summary>
        private void ReadCIO01()
        {
            if (plc != null && IsConnected)
            {
                plc.GetBitState(PlcMemory.CIO, "0.1", out short state);

                cbCIO.IsChecked = (state == 1);
            }
        }
        /// <summary>
        /// 写 CIO 0.1
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbCIO_Click(object sender, RoutedEventArgs e)
        {
            if (plc != null && IsConnected)
            {
                BitState state = (cbCIO.IsChecked != null && (bool)cbCIO.IsChecked) ? BitState.ON : BitState.OFF;
                plc.SetBitState(PlcMemory.CIO, "0.1", state);
            }
        }
        #endregion

        #region D1.15 操作
        /// <summary>
        /// 读D1.15
        /// </summary>
        private void ReadD115()
        {
            if (plc != null && IsConnected)
            {
                plc.GetBitState(PlcMemory.DM, "1.15", out short state);
                cbD.IsChecked = (state == 1);
            }
        }

        /// <summary>
        /// 写D 1.15
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbD_Click(object sender, RoutedEventArgs e)
        {
            if (plc != null && IsConnected)
            {
                BitState state = (cbD.IsChecked != null && (bool)cbD.IsChecked) ? BitState.ON : BitState.OFF;
                plc.SetBitState(PlcMemory.DM, "1.15", state);
            }
        }
        #endregion

        #region D5 操作
        private void ReadD5()
        {
            if (plc != null && IsConnected)
            {
                plc.ReadWord( PlcMemory.DM, 5,out short rst);
                txtD5.Text = rst.ToString();
            }
        }

        private void txtD5_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtD5.Text != "")
            {
                if (plc != null && IsConnected)
                {
                    short val = short.Parse(txtD5.Text);
                    plc.WriteWord(PlcMemory.DM, 5, val);
                }
            }
        }
        #endregion
    }
}
