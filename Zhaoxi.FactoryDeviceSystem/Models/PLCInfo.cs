using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhaoxi.FactoryDeviceSystem.Models
{
    public class PLCInfo
    {
        //Cpu类型
        public CpuType CpuType { get; set; }
        //Ip地址
        public string Ip {  get; set; }
        //端口号
        public int Port { get; set; }
        //机架
        public short Rack { get; set; }
        //插槽
        public short Slot {  get; set; }
    }
}
