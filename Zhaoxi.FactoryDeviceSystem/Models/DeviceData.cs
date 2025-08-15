using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhaoxi.FactoryDeviceSystem.Models
{
    //设备数据信息
    public  class DeviceData
    {
        public int Power { get; set; }
        public decimal Temperature {  get; set; }
        public int Speed {  get; set; }
        public decimal Pressure {  get; set; }
    }
}
