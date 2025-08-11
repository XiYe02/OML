using FinsTcp.Study.Lib.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinsTcp.Study.Lib
{
    /// <summary>
    /// 多地址非连续读参数模型
    /// </summary>
    public class MultiReadParas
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
        /// bit地址
        /// </summary>
        public byte BitAddr { get; set; }

        /// <summary>
        /// 数据类型(word bit)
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
                        //....自行补充
                }
            }
        }

        /// <summary>
        /// 解析的数据
        /// </summary>
        public object RstData { get; set; }
    }
}
