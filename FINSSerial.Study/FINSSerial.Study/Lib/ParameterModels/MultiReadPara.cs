using FINSSerial.Study.Lib.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINSSerial.Study.Lib.ParameterModels
{
    /// <summary>
    /// 多地址非连续多参数模型
    /// </summary>
    public class MultiReadPara
    {
        /// <summary>
        /// 存储区
        /// </summary>
        public Areas Area { get; set; }

        /// <summary>
        /// word地址
        /// </summary>
        public short WordAddr { get; set; }

        /// <summary>
        /// 位地址
        /// </summary>
        public byte BitAddr { get; set; }

        /// <summary>
        /// 数据类型(word、bit)。根据Area处理的
        /// </summary>
        public DataType DataType
        {
            get
            {
                switch (Area)
                {
                    case Areas.DWord:
                    case Areas.CIOWrod:
                        return DataType.Word;

                    case Areas.DBit:
                    case Areas.CIOBit:
                        return DataType.Bit;

                    default:
                        return DataType.Word;
                }
            }
        }

        /// <summary>
        /// 解析出来的数据
        /// </summary>
        public object ReadData { get; set; }
    }
}
