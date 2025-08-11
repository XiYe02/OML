using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINSSerial.Study.Lib.Common
{
    /// <summary>
    /// 启动模式
    /// </summary>
    public enum RunModel
    {
        Monitor = 0x02,//监控
        Normal = 0x04//普通模式
    }
}
