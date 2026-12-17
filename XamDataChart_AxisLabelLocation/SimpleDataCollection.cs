using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XamDataChart_AxisLabelLocation
{
    public class SimpleDataCollection : ObservableCollection<SimpleDataPoint>
    {
        public SimpleDataCollection()
        {
            this.Add(new SimpleDataPoint() { Label = "1", Value1 = 3.0, Value2 = 5.0 });
            this.Add(new SimpleDataPoint() { Label = "2", Value1 = 2.0, Value2 = 3.0 });
            this.Add(new SimpleDataPoint() { Label = "3", Value1 = 3.0, Value2 = 1.0 });
            this.Add(new SimpleDataPoint() { Label = "4", Value1 = 4.0, Value2 = 2.0 });
            this.Add(new SimpleDataPoint() { Label = "5", Value1 = 5.0, Value2 = 7.0 });
            this.Add(new SimpleDataPoint() { Label = "6", Value1 = 6.0, Value2 = 5.0 });
            this.Add(new SimpleDataPoint() { Label = "7", Value1 = 5.0, Value2 = 6.0 });

        }
    }

    /// 
    /// 文字列および double 値のペアに対するシンプルなストレージ クラス
    /// 
    public class SimpleDataPoint
    {
        public double Value1 { get; set; }
        public double Value2 { get; set; }
        public string Label { get; set; }
    }
}
