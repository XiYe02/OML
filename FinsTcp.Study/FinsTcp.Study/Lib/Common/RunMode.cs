using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinsTcp.Study.Lib.Common
{
    /// <summary>
    /// PLC启动模式
    /// </summary>
    public enum RunMode
    {
        /// <summary>
        /// 监控模式
        /// </summary>
        Monitor=0x02,

        /// <summary>
        /// 正常模式
        /// </summary>
        Normal=0x04
    }
}
