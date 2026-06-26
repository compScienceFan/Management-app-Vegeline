using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApexCharts;

namespace Isuv.ManagementApp.Data
{

    public class ChartData
    {
        public ChartData(string label, long value)
        {
            Label = label;
            _value = value;
        }

        public const long KILO = 1024;
        public const long MEGA = 1024 * 1024;
        public const long GIGA = 1024 * 1024 * 1024;

        private long _value;
        public long Value
        {
            get { return _value; }
            set { _value = value; }
        }
        public decimal ValueKilo
        {
            get { return _value / (decimal)KILO; }
            set { _value = Convert.ToInt64(value * KILO); }
        }
        public decimal ValueMega
        {
            get { return _value / (decimal)MEGA; }
            set { _value = Convert.ToInt64(value * MEGA); }
        }
        public decimal ValueGiga
        {
            get { return _value / (decimal)GIGA; }
            set { _value = Convert.ToInt64(value * GIGA); }
        }
        public decimal ValueDividedBy3600
        {
            get { return _value / (decimal)3600; }
            set { _value = Convert.ToInt64(value * 3600); }
        }

        public string Label { get; set; }

        // All charts share them (y values/labels formatting and no toolbar)
        private static ApexChartOptions<ChartData> generateSharedOptions(string unit, bool IsDecimal)
        {
            var format = $"function (value) {{ return value.toFixed(0) + ' {unit}'; }}";
            if (IsDecimal)
                format = $"function (value) {{ return Number(value).toLocaleString('sl-SI') + ' {unit}'; }}";

            ApexChartOptions<ChartData> options = new()
            {
                Yaxis = new()
                {
                    new()
                    {
                        Labels = new()
                        {
                            // expects javascript function (argument is value(number) on y-axis)
                            Formatter = format
                        }
                    }
                },
                Chart = new()
                {
                    Toolbar = new() { Show = false }
                },
                Theme = new()
                {
                    Mode = Mode.Dark
                }
            };

            return options;
        }

        // every chart instance needs its own options instance (possibly a library bug)
        public static ApexChartOptions<ChartData> GetChartOptions(string unit = "", bool IsDecimal = false)
        {
            var options = generateSharedOptions(unit, IsDecimal);
            return options;
        }

        public static ApexChartOptions<ChartData> GetChartOptionsFixedScale(string unit = "", int min = 0, int max = 100, int tickAmount = 10, bool IsDecimal = false)
        {
            var options = generateSharedOptions(unit, IsDecimal);
            options.Yaxis.First().TickAmount = tickAmount;
            options.Yaxis.First().Min = min;
            options.Yaxis.First().Max = max;

            return options;
        }

        public static ApexChartOptions<ChartData> GetChartOptionsAdditionalColors(string unit = "", bool IsDecimal = false)
        {
            var options = generateSharedOptions(unit, IsDecimal);
            options.Colors = new()
            {
                "#008FFB",
                "#00E396",
                "#FEB019",
                "#FF4560",
                "#775DD0",
                "#2B908F",
                "#F86624",
                "#A300D6",
                "#A5978B"
            };

            return options;
        }
    }
}
