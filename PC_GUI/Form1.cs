using Modbus.Device;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PC_Arduino_ModeBus
{
    public partial class Form1 : Form
    {
        SerialPort _port;
        ModbusSerialMaster _master;

        float temp1 = 0.01f;
        float humi1 = 0.01f;
        float cds  = 0.01f;

        private int xCount = 60; // x축범례

        public Form1()
        {
            InitializeComponent();
        }
        private void init_modbus()
        {

            try
            {
                // Intialize serial port
                string portName = Environment.OSVersion.Platform == PlatformID.Win32NT ? "COM6" : "/dev/serial2";
                // string portName = Environment.OSVersion.Platform == PlatformID.Win32NT ? "COM29" : "/dev/serial29";
                // _port = new SerialPort(portName, 38400);
                _port = new SerialPort(portName, 9600);
                _port.DataBits = 8;
                _port.Parity = Parity.None;
                _port.StopBits = StopBits.One;
                _port.ReadTimeout = 2000;
                _port.WriteTimeout = 2000;
                _port.Open();

                // Initialize Modbus master
                _master = ModbusSerialMaster.CreateRtu(_port);
            }
            catch (Exception ex)
            {
                MessageBox.Show(" 시리얼 장치 연결 필요 (" + ex.Message.ToString() + ")");
            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            init_modbus();
            chartSetting1();
            chartSetting2();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (_port.IsOpen)
            {
                var read_mcp = _master.ReadHoldingRegisters(1, 0, 3);
                // var read_mcp = _master.ReadHoldingRegisters(SLAVE_ADDRESS, 5, 9);
                temp1 = read_mcp[0] * 0.01f;
                humi1 = read_mcp[1] * 0.01f;
                cds = read_mcp[2];

                textBox_temp.Text = temp1.ToString("N2");
                textBox_humi.Text = humi1.ToString("N2");
                textBox_cds.Text = cds.ToString();


                chart1.Series["Temperature"].Points.Add(temp1);
                chart2.Series["Humidity"].Points.Add(humi1);

                chart2.ChartAreas["draw"].AxisX.Maximum = (chart2.Series[0].Points.Count >= xCount) ? chart2.Series[0].Points.Count : xCount;
                chart1.ChartAreas["draw"].AxisX.Maximum = (chart1.Series[0].Points.Count >= xCount) ? chart1.Series[0].Points.Count : xCount;

            }
        }
        private void chartSetting1()
        {
            chart1.ChartAreas.Clear();
            chart1.ChartAreas.Add("draw");
            chart1.ChartAreas["draw"].AxisX.Minimum = 0;
            chart1.ChartAreas["draw"].AxisX.Maximum = xCount;
            chart1.ChartAreas["draw"].AxisX.Interval = xCount / 1000;
            chart1.ChartAreas["draw"].AxisX.MajorGrid.LineColor = Color.WhiteSmoke;
            chart1.ChartAreas["draw"].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart1.ChartAreas["draw"].AxisY.Minimum = 0;
            chart1.ChartAreas["draw"].AxisY.Maximum = 50;
            //chart2.ChartAreas["draw"].AxisY.Maximum = 10;
            chart1.ChartAreas["draw"].AxisY.Interval = 5;
            chart1.ChartAreas["draw"].AxisY.MajorGrid.LineColor = Color.WhiteSmoke;
            chart1.ChartAreas["draw"].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart1.ChartAreas["draw"].BackColor = Color.White;

            chart1.ChartAreas["draw"].CursorX.AutoScroll = true;
            chart1.ChartAreas["draw"].AxisX.ScaleView.Zoomable = true;
            chart1.ChartAreas["draw"].AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll;
            chart1.ChartAreas["draw"].AxisX.ScrollBar.ButtonColor = Color.LightSteelBlue;



            chart1.Series.Clear();
            chart1.Series.Add("Temperature");
            //chart2.Series["TemCell"].ChartType = SeriesChartType.Line;
            chart1.Series["Temperature"].ChartType = SeriesChartType.Spline;
            chart1.Series["Temperature"].Color = Color.DarkCyan;
            chart1.Series["Temperature"].BorderWidth = 1;



            //if (chart2.Legends.Count > 0)	// 범례를 안보이게 한다
            //    chart2.Legends.RemoveAt(0);
        }
        private void chartSetting2()
        {
            chart2.ChartAreas.Clear();
            chart2.ChartAreas.Add("draw");
            chart2.ChartAreas["draw"].AxisX.Minimum = 0;
            chart2.ChartAreas["draw"].AxisX.Maximum = xCount;
            chart2.ChartAreas["draw"].AxisX.Interval = xCount / 1000;
            chart2.ChartAreas["draw"].AxisX.MajorGrid.LineColor = Color.WhiteSmoke;
            chart2.ChartAreas["draw"].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart2.ChartAreas["draw"].AxisY.Minimum = 0;
            chart2.ChartAreas["draw"].AxisY.Maximum = 100;
            //chart2.ChartAreas["draw"].AxisY.Maximum = 10;
            chart2.ChartAreas["draw"].AxisY.Interval = 10;
            chart2.ChartAreas["draw"].AxisY.MajorGrid.LineColor = Color.WhiteSmoke;
            chart2.ChartAreas["draw"].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            chart2.ChartAreas["draw"].BackColor = Color.White;

            chart2.ChartAreas["draw"].CursorX.AutoScroll = true;
            chart2.ChartAreas["draw"].AxisX.ScaleView.Zoomable = true;
            chart2.ChartAreas["draw"].AxisX.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll;
            chart2.ChartAreas["draw"].AxisX.ScrollBar.ButtonColor = Color.LightSteelBlue;



            chart2.Series.Clear();
            chart2.Series.Add("Humidity");
            //chart2.Series["TemCell"].ChartType = SeriesChartType.Line;
            chart2.Series["Humidity"].ChartType = SeriesChartType.Spline;
            chart2.Series["Humidity"].Color = Color.DarkCyan;
            chart2.Series["Humidity"].BorderWidth = 1;



            //if (chart2.Legends.Count > 0)	// 범례를 안보이게 한다
            //    chart2.Legends.RemoveAt(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _master.WriteSingleCoil(1, 0, true);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _master.WriteSingleCoil(1, 0, false);
        }
    }
}
