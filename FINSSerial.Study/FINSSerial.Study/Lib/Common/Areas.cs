using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINSSerial.Study.Lib.Common
{
    /// <summary>
    /// 存储区
    /// </summary>
    public enum Areas
    {
        /// <summary>
        /// CIO区bit操作
        /// </summary>
        CIOBit = 0x30,

        /// <summary>
        /// CIO区word操作
        /// </summary>
        CIOWrod = 0xB0,

        /// <summary>
        /// D区bit操作
        /// </summary>
        DBit = 0x02,

        /// <summary>
        /// D区word操作
        /// </summary>
        DWord = 0x82,
        //....自行补充
    }
}
