using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINSSerial.Study.Lib.Common
{
    /// <summary>
    /// 错误字典
    /// </summary>
    public class ErrorDic
    {
        public static Dictionary<string, string> ErrorMsg { get; set; } = new Dictionary<string, string>()
        {
            {"0000", "正常完成"},
            {"0001", "服务已取消"},

            {"0101", "本地节点不在网络中"},
            {"0102", "Token 超时"},
            {"0103", "重试失败"},
            {"0104", "发送帧过多"},
            {"0105", "节点地址范围错误"},
            {"0106", "节点地址重复"},

            //自行补充
        };
    }
}
