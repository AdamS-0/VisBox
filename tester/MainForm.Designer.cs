/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 02.05.2021
 * Time: 08:09
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace tester
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private VisBox.Lamp lamp1;
		private System.Windows.Forms.Timer timer1;
		private VisBox.Bar bar1;
		private VisBox.ZipBar zipBar1;
		private VisBox.PushButton pushButton1;
		private VisBox.PushButton pushButton2;
		private VisBox.PushButton pushButton3;
		private VisBox.PushButton pushButton6;
		private VisBox.PushButton pushButton7;
		private VisBox.PushButton pushButton8;
		private VisBox.Lamp lamp2;
		private VisBox.ZipBar zipBar2;
		private VisBox.Lamp lamp3;
		private VisBox.Lamp lamp4;
		private VisBox.ZipBar zipBar3;
		private VisBox.ZipBar zipBar4;
		private VisBox.ZipBar zipBar5;
		private VisBox.ZipBar zipBar6;
		private VisBox.ZipBar zipBar10;
		private System.Windows.Forms.Label label2;
		private VisBox.DisplaySegmentManager displaySegmentManager1;
		private VisBox.DisplaySegmentManager displaySegmentManager2;
		private VisBox.DisplaySegmentManager displaySegmentManager3;
		private VisBox.DisplaySegment displaySegment1;
		private VisBox.DisplaySegment displaySegment2;
		private VisBox.DisplaySegment displaySegment3;
		private VisBox.DisplaySegment displaySegment4;
		private VisBox.DisplaySegment displaySegment5;
		private VisBox.DisplaySegment displaySegment6;
		private VisBox.Display14Segment display14Segment1;
		private VisBox.Display14Segment display14Segment2;
		private VisBox.Display14Segment display14Segment3;
		private VisBox.Display14Segment display14Segment4;
		private VisBox.Display14Segment display14Segment5;
		private VisBox.Display14Segment display14Segment6;
		private VisBox.Display14Segment display14Segment7;
		private VisBox.Display14Segment display14Segment8;
		private VisBox.Display14Segment display14Segment9;
		private VisBox.Display14Segment display14Segment10;
		private VisBox.Display14Segment display14SegmentLoading;
		private VisBox.PushButtonManager pushButtonManager1;
		private VisBox.PushButtonManager pushButtonManager2;
		private VisBox.AnalogMeter analogMeter1;
		private VisBox.AnalogMeter analogMeter2;
		private VisBox.Switch switch1;
		private VisBox.ControlKnob controlKnob1;
		private VisBox.LCDDisplay lcdDisplay1;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.TextBox textBox1;
		private VisBox.Plot plot1;
		private System.Windows.Forms.TextBox txtBxPlotMarker;
		private VisBox.ZipBar zipBar7;
		private VisBox.TreeDetailsView treeDetailsView1;
		private System.Windows.Forms.Label lblPlotDataCursor;
		private System.Windows.Forms.GroupBox grpBxLcdDisplay;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.GroupBox grpBxKnob;
		private System.Windows.Forms.Panel p7SegmentDisplayArray;
		private System.Windows.Forms.GroupBox grpBxSliders;
		private System.Windows.Forms.GroupBox grpBxLampsBtns;
		private System.Windows.Forms.GroupBox grpBxPlot;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.GroupBox grpBxSegmentDisplay;
		private System.Windows.Forms.GroupBox grpBxBar;
		private System.Windows.Forms.GroupBox grpBxTreeDetailsView;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
		    this.components = new System.ComponentModel.Container();
		    System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
		    VisBox.AxisLimits axisLimits3 = new VisBox.AxisLimits();
		    VisBox.AxisLimits axisLimits4 = new VisBox.AxisLimits();
		    VisBox.AxisMargin axisMargin2 = new VisBox.AxisMargin();
		    VisBox.TreeDetailsViewColumnItem treeDetailsViewColumnItem4 = new VisBox.TreeDetailsViewColumnItem();
		    VisBox.TreeDetailsViewColumnItem treeDetailsViewColumnItem5 = new VisBox.TreeDetailsViewColumnItem();
		    VisBox.TreeDetailsViewColumnItem treeDetailsViewColumnItem6 = new VisBox.TreeDetailsViewColumnItem();
		    VisBox.TreeDetailsViewItem treeDetailsViewItem5 = new VisBox.TreeDetailsViewItem();
		    VisBox.TreeDetailsViewItem treeDetailsViewItem6 = new VisBox.TreeDetailsViewItem();
		    VisBox.TreeDetailsViewSubItem treeDetailsViewSubItem6 = new VisBox.TreeDetailsViewSubItem();
		    VisBox.TreeDetailsViewItem treeDetailsViewItem7 = new VisBox.TreeDetailsViewItem();
		    VisBox.TreeDetailsViewSubItem treeDetailsViewSubItem7 = new VisBox.TreeDetailsViewSubItem();
		    VisBox.TreeDetailsViewItem treeDetailsViewItem8 = new VisBox.TreeDetailsViewItem();
		    VisBox.TreeDetailsViewSubItem treeDetailsViewSubItem8 = new VisBox.TreeDetailsViewSubItem();
		    VisBox.TreeDetailsViewSubItem treeDetailsViewSubItem9 = new VisBox.TreeDetailsViewSubItem();
		    VisBox.TreeDetailsViewSubItem treeDetailsViewSubItem10 = new VisBox.TreeDetailsViewSubItem();
		    this.lamp1 = new VisBox.Lamp();
		    this.timer1 = new System.Windows.Forms.Timer(this.components);
		    this.bar1 = new VisBox.Bar();
		    this.zipBar1 = new VisBox.ZipBar();
		    this.pushButton1 = new VisBox.PushButton();
		    this.pushButtonManager1 = new VisBox.PushButtonManager();
		    this.pushButton2 = new VisBox.PushButton();
		    this.pushButton3 = new VisBox.PushButton();
		    this.pushButtonManager2 = new VisBox.PushButtonManager();
		    this.pushButton6 = new VisBox.PushButton();
		    this.pushButton7 = new VisBox.PushButton();
		    this.pushButton8 = new VisBox.PushButton();
		    this.lamp2 = new VisBox.Lamp();
		    this.zipBar2 = new VisBox.ZipBar();
		    this.lamp3 = new VisBox.Lamp();
		    this.lamp4 = new VisBox.Lamp();
		    this.zipBar3 = new VisBox.ZipBar();
		    this.zipBar4 = new VisBox.ZipBar();
		    this.zipBar5 = new VisBox.ZipBar();
		    this.zipBar6 = new VisBox.ZipBar();
		    this.zipBar10 = new VisBox.ZipBar();
		    this.label2 = new System.Windows.Forms.Label();
		    this.displaySegmentManager1 = new VisBox.DisplaySegmentManager();
		    this.displaySegmentManager2 = new VisBox.DisplaySegmentManager();
		    this.displaySegmentManager3 = new VisBox.DisplaySegmentManager();
		    this.displaySegment1 = new VisBox.DisplaySegment();
		    this.displaySegment2 = new VisBox.DisplaySegment();
		    this.displaySegment3 = new VisBox.DisplaySegment();
		    this.displaySegment4 = new VisBox.DisplaySegment();
		    this.displaySegment5 = new VisBox.DisplaySegment();
		    this.displaySegment6 = new VisBox.DisplaySegment();
		    this.display14Segment1 = new VisBox.Display14Segment();
		    this.display14Segment2 = new VisBox.Display14Segment();
		    this.display14Segment3 = new VisBox.Display14Segment();
		    this.display14Segment4 = new VisBox.Display14Segment();
		    this.display14Segment5 = new VisBox.Display14Segment();
		    this.display14Segment6 = new VisBox.Display14Segment();
		    this.display14Segment7 = new VisBox.Display14Segment();
		    this.display14Segment8 = new VisBox.Display14Segment();
		    this.display14Segment9 = new VisBox.Display14Segment();
		    this.display14Segment10 = new VisBox.Display14Segment();
		    this.display14SegmentLoading = new VisBox.Display14Segment();
		    this.analogMeter1 = new VisBox.AnalogMeter();
		    this.analogMeter2 = new VisBox.AnalogMeter();
		    this.switch1 = new VisBox.Switch();
		    this.lcdDisplay1 = new VisBox.LCDDisplay();
		    this.button1 = new System.Windows.Forms.Button();
		    this.textBox1 = new System.Windows.Forms.TextBox();
		    this.plot1 = new VisBox.Plot();
		    this.txtBxPlotMarker = new System.Windows.Forms.TextBox();
		    this.zipBar7 = new VisBox.ZipBar();
		    this.treeDetailsView1 = new VisBox.TreeDetailsView();
		    this.lblPlotDataCursor = new System.Windows.Forms.Label();
		    this.grpBxLcdDisplay = new System.Windows.Forms.GroupBox();
		    this.panel1 = new System.Windows.Forms.Panel();
		    this.grpBxKnob = new System.Windows.Forms.GroupBox();
		    this.p7SegmentDisplayArray = new System.Windows.Forms.Panel();
		    this.grpBxSliders = new System.Windows.Forms.GroupBox();
		    this.grpBxLampsBtns = new System.Windows.Forms.GroupBox();
		    this.grpBxPlot = new System.Windows.Forms.GroupBox();
		    this.label1 = new System.Windows.Forms.Label();
		    this.grpBxSegmentDisplay = new System.Windows.Forms.GroupBox();
		    this.grpBxBar = new System.Windows.Forms.GroupBox();
		    this.grpBxTreeDetailsView = new System.Windows.Forms.GroupBox();
		    this.controlKnob1 = new VisBox.ControlKnob();
		    this.grpBxLcdDisplay.SuspendLayout();
		    this.panel1.SuspendLayout();
		    this.grpBxKnob.SuspendLayout();
		    this.p7SegmentDisplayArray.SuspendLayout();
		    this.grpBxSliders.SuspendLayout();
		    this.grpBxLampsBtns.SuspendLayout();
		    this.grpBxPlot.SuspendLayout();
		    this.grpBxSegmentDisplay.SuspendLayout();
		    this.grpBxBar.SuspendLayout();
		    this.grpBxTreeDetailsView.SuspendLayout();
		    this.SuspendLayout();
		    // 
		    // lamp1
		    // 
		    this.lamp1.BackColor = System.Drawing.SystemColors.Control;
		    this.lamp1.BorderWidth = 2F;
		    this.lamp1.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.lamp1.Location = new System.Drawing.Point(6, 16);
		    this.lamp1.Name = "lamp1";
		    this.lamp1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.lamp1.Size = new System.Drawing.Size(43, 32);
		    this.lamp1.TabIndex = 0;
		    this.lamp1.Text = "Lamp1";
		    this.lamp1.DoubleClick += new System.EventHandler(this.Lamp1DoubleClick);
		    // 
		    // timer1
		    // 
		    this.timer1.Tick += new System.EventHandler(this.Timer1Tick);
		    // 
		    // bar1
		    // 
		    this.bar1.BackColor = System.Drawing.SystemColors.Control;
		    this.bar1.BorderRound = 8;
		    this.bar1.BorderWidth = 2F;
		    this.bar1.ColorBackGround = System.Drawing.Color.Gainsboro;
		    this.bar1.ColorFill = System.Drawing.Color.Silver;
		    this.bar1.ColorOff = System.Drawing.Color.Empty;
		    this.bar1.ColorOn = System.Drawing.Color.Empty;
		    this.bar1.Dock = System.Windows.Forms.DockStyle.Fill;
		    this.bar1.FlatStyle = VisBox.VisElement.VisFlatStyle.Collapsed;
		    this.bar1.Location = new System.Drawing.Point(6, 39);
		    this.bar1.Name = "bar1";
		    this.bar1.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
		    this.bar1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.bar1.Size = new System.Drawing.Size(353, 32);
		    this.bar1.TabIndex = 4;
		    this.bar1.Text = null;
		    this.bar1.Value = 0.15F;
		    // 
		    // zipBar1
		    // 
		    this.zipBar1.BorderWidth = 2F;
		    this.zipBar1.Dock = System.Windows.Forms.DockStyle.Top;
		    this.zipBar1.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar1.Location = new System.Drawing.Point(6, 16);
		    this.zipBar1.Name = "zipBar1";
		    this.zipBar1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar1.Parts = 5;
		    this.zipBar1.Size = new System.Drawing.Size(353, 23);
		    this.zipBar1.TabIndex = 5;
		    this.zipBar1.Text = null;
		    this.zipBar1.ValueChanged += new System.EventHandler(this.ZipBar1ValueChanged);
		    // 
		    // pushButton1
		    // 
		    this.pushButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
		    this.pushButton1.ColorBorder = System.Drawing.SystemColors.Control;
		    this.pushButton1.ColorButton = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
		    this.pushButton1.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.pushButton1.LayoutShape = VisBox.VisElement.Shape.Ellipse;
		    this.pushButton1.Location = new System.Drawing.Point(11, 54);
		    this.pushButton1.Name = "pushButton1";
		    this.pushButton1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.pushButton1.PushButtonManager = this.pushButtonManager1;
		    this.pushButton1.Size = new System.Drawing.Size(32, 32);
		    this.pushButton1.TabIndex = 6;
		    this.pushButton1.Text = null;
		    this.pushButton1.WithLight = true;
		    this.pushButton1.StateChanged += new System.EventHandler(this.PushButton1StateChanged);
		    // 
		    // pushButton2
		    // 
		    this.pushButton2.ColorButton = System.Drawing.SystemColors.Control;
		    this.pushButton2.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.pushButton2.Location = new System.Drawing.Point(55, 54);
		    this.pushButton2.Name = "pushButton2";
		    this.pushButton2.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.pushButton2.PushButtonManager = this.pushButtonManager1;
		    this.pushButton2.Size = new System.Drawing.Size(32, 32);
		    this.pushButton2.TabIndex = 7;
		    this.pushButton2.Text = null;
		    this.pushButton2.StateChanged += new System.EventHandler(this.PushButton2StateChanged);
		    // 
		    // pushButton3
		    // 
		    this.pushButton3.ColorBorder = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
		    this.pushButton3.ColorButton = System.Drawing.SystemColors.Control;
		    this.pushButton3.FlatStyle = VisBox.VisElement.VisFlatStyle.Collapsed;
		    this.pushButton3.Location = new System.Drawing.Point(171, 16);
		    this.pushButton3.Name = "pushButton3";
		    this.pushButton3.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.pushButton3.PushButtonManager = this.pushButtonManager2;
		    this.pushButton3.Size = new System.Drawing.Size(70, 32);
		    this.pushButton3.TabIndex = 8;
		    this.pushButton3.Text = "One";
		    this.pushButton3.StateChanged += new System.EventHandler(this.PushButton3StateChanged);
		    // 
		    // pushButton6
		    // 
		    this.pushButton6.ColorButton = System.Drawing.SystemColors.Control;
		    this.pushButton6.FlatStyle = VisBox.VisElement.VisFlatStyle.Collapsed;
		    this.pushButton6.Location = new System.Drawing.Point(171, 54);
		    this.pushButton6.Name = "pushButton6";
		    this.pushButton6.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.pushButton6.PushButtonManager = this.pushButtonManager2;
		    this.pushButton6.Size = new System.Drawing.Size(70, 32);
		    this.pushButton6.TabIndex = 11;
		    this.pushButton6.Text = "Two";
		    this.pushButton6.StateChanged += new System.EventHandler(this.PushButton6StateChanged);
		    // 
		    // pushButton7
		    // 
		    this.pushButton7.ColorButton = System.Drawing.SystemColors.Control;
		    this.pushButton7.ColorOff = System.Drawing.Color.Green;
		    this.pushButton7.ColorOn = System.Drawing.Color.Lime;
		    this.pushButton7.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.pushButton7.Location = new System.Drawing.Point(282, 54);
		    this.pushButton7.Name = "pushButton7";
		    this.pushButton7.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.pushButton7.Size = new System.Drawing.Size(67, 32);
		    this.pushButton7.TabIndex = 10;
		    this.pushButton7.Text = null;
		    this.pushButton7.WithLight = true;
		    // 
		    // pushButton8
		    // 
		    this.pushButton8.BackColor = System.Drawing.SystemColors.Control;
		    this.pushButton8.ColorBorder = System.Drawing.SystemColors.Control;
		    this.pushButton8.ColorButton = System.Drawing.SystemColors.Control;
		    this.pushButton8.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.pushButton8.LayoutShape = VisBox.VisElement.Shape.Ellipse;
		    this.pushButton8.Location = new System.Drawing.Point(282, 16);
		    this.pushButton8.Name = "pushButton8";
		    this.pushButton8.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.pushButton8.Size = new System.Drawing.Size(67, 32);
		    this.pushButton8.TabIndex = 13;
		    this.pushButton8.Text = "Test 123";
		    // 
		    // lamp2
		    // 
		    this.lamp2.BackColor = System.Drawing.SystemColors.Control;
		    this.lamp2.BorderWidth = 2F;
		    this.lamp2.Location = new System.Drawing.Point(133, 54);
		    this.lamp2.Name = "lamp2";
		    this.lamp2.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.lamp2.Size = new System.Drawing.Size(32, 32);
		    this.lamp2.TabIndex = 15;
		    this.lamp2.Text = null;
		    // 
		    // zipBar2
		    // 
		    this.zipBar2.BorderWidth = 2F;
		    this.zipBar2.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar2.LayoutDirection = VisBox.VisElement.Direction.Vertical;
		    this.zipBar2.Location = new System.Drawing.Point(9, 16);
		    this.zipBar2.Name = "zipBar2";
		    this.zipBar2.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar2.Parts = 6;
		    this.zipBar2.Size = new System.Drawing.Size(23, 115);
		    this.zipBar2.TabIndex = 16;
		    this.zipBar2.Text = null;
		    this.zipBar2.ValueChanged += new System.EventHandler(this.ZipBar2ValueChanged);
		    // 
		    // lamp3
		    // 
		    this.lamp3.BackColor = System.Drawing.SystemColors.Control;
		    this.lamp3.BorderWidth = 2F;
		    this.lamp3.ColorOff = System.Drawing.Color.Chocolate;
		    this.lamp3.ColorOn = System.Drawing.Color.Orange;
		    this.lamp3.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.lamp3.Location = new System.Drawing.Point(55, 16);
		    this.lamp3.Name = "lamp3";
		    this.lamp3.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.lamp3.Size = new System.Drawing.Size(32, 32);
		    this.lamp3.TabIndex = 17;
		    this.lamp3.Text = null;
		    // 
		    // lamp4
		    // 
		    this.lamp4.BackColor = System.Drawing.SystemColors.Control;
		    this.lamp4.BorderWidth = 2F;
		    this.lamp4.ColorOff = System.Drawing.Color.DarkGreen;
		    this.lamp4.ColorOn = System.Drawing.Color.Lime;
		    this.lamp4.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.lamp4.Location = new System.Drawing.Point(133, 16);
		    this.lamp4.Name = "lamp4";
		    this.lamp4.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.lamp4.Size = new System.Drawing.Size(32, 32);
		    this.lamp4.TabIndex = 18;
		    this.lamp4.Text = null;
		    // 
		    // zipBar3
		    // 
		    this.zipBar3.BorderWidth = 2F;
		    this.zipBar3.Fix2Nearby = true;
		    this.zipBar3.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar3.Location = new System.Drawing.Point(35, 113);
		    this.zipBar3.Name = "zipBar3";
		    this.zipBar3.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar3.Parts = 2;
		    this.zipBar3.Size = new System.Drawing.Size(134, 26);
		    this.zipBar3.TabIndex = 19;
		    this.zipBar3.Text = "test";
		    this.zipBar3.ValueChanged += new System.EventHandler(this.ZipBar10ValueChanged);
		    // 
		    // zipBar4
		    // 
		    this.zipBar4.BorderWidth = 2F;
		    this.zipBar4.Fix2Nearby = true;
		    this.zipBar4.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar4.Location = new System.Drawing.Point(35, 87);
		    this.zipBar4.Name = "zipBar4";
		    this.zipBar4.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar4.Parts = 3;
		    this.zipBar4.Size = new System.Drawing.Size(134, 23);
		    this.zipBar4.TabIndex = 20;
		    this.zipBar4.Text = null;
		    this.zipBar4.ValueChanged += new System.EventHandler(this.ZipBar10ValueChanged);
		    // 
		    // zipBar5
		    // 
		    this.zipBar5.BorderWidth = 2F;
		    this.zipBar5.Fix2Nearby = true;
		    this.zipBar5.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar5.Location = new System.Drawing.Point(35, 61);
		    this.zipBar5.Name = "zipBar5";
		    this.zipBar5.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar5.Parts = 4;
		    this.zipBar5.Size = new System.Drawing.Size(134, 23);
		    this.zipBar5.TabIndex = 21;
		    this.zipBar5.Text = null;
		    this.zipBar5.ValueChanged += new System.EventHandler(this.ZipBar10ValueChanged);
		    // 
		    // zipBar6
		    // 
		    this.zipBar6.BorderWidth = 2F;
		    this.zipBar6.Fix2Nearby = true;
		    this.zipBar6.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar6.Location = new System.Drawing.Point(35, 35);
		    this.zipBar6.Name = "zipBar6";
		    this.zipBar6.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar6.Parts = 5;
		    this.zipBar6.Size = new System.Drawing.Size(134, 23);
		    this.zipBar6.TabIndex = 22;
		    this.zipBar6.Text = null;
		    this.zipBar6.ValueChanged += new System.EventHandler(this.ZipBar10ValueChanged);
		    // 
		    // zipBar10
		    // 
		    this.zipBar10.BorderWidth = 2F;
		    this.zipBar10.Fix2Nearby = true;
		    this.zipBar10.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar10.Location = new System.Drawing.Point(6, 145);
		    this.zipBar10.Name = "zipBar10";
		    this.zipBar10.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar10.Parts = 20;
		    this.zipBar10.Size = new System.Drawing.Size(163, 23);
		    this.zipBar10.TabIndex = 26;
		    this.zipBar10.Text = null;
		    this.zipBar10.ValueChanged += new System.EventHandler(this.ZipBar10ValueChanged);
		    // 
		    // label2
		    // 
		    this.label2.Location = new System.Drawing.Point(34, 16);
		    this.label2.Name = "label2";
		    this.label2.Size = new System.Drawing.Size(137, 16);
		    this.label2.TabIndex = 27;
		    this.label2.Text = "label2";
		    // 
		    // displaySegment1
		    // 
		    this.displaySegment1.BackColor = System.Drawing.Color.Black;
		    this.displaySegment1.ColorInner = System.Drawing.Color.Black;
		    this.displaySegment1.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.displaySegment1.Location = new System.Drawing.Point(9, 16);
		    this.displaySegment1.Margin = new System.Windows.Forms.Padding(0);
		    this.displaySegment1.Name = "displaySegment1";
		    this.displaySegment1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.displaySegment1.Scale = 1F;
		    this.displaySegment1.Segments = "10000000";
		    this.displaySegment1.ShowDot = true;
		    this.displaySegment1.Size = new System.Drawing.Size(32, 48);
		    this.displaySegment1.TabIndex = 28;
		    this.displaySegment1.Text = "displaySegment1";
		    // 
		    // displaySegment2
		    // 
		    this.displaySegment2.BackColor = System.Drawing.Color.Black;
		    this.displaySegment2.ColorInner = System.Drawing.Color.Black;
		    this.displaySegment2.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.displaySegment2.Location = new System.Drawing.Point(41, 16);
		    this.displaySegment2.Margin = new System.Windows.Forms.Padding(0);
		    this.displaySegment2.Name = "displaySegment2";
		    this.displaySegment2.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.displaySegment2.Scale = 1F;
		    this.displaySegment2.ShowDot = true;
		    this.displaySegment2.Size = new System.Drawing.Size(32, 48);
		    this.displaySegment2.TabIndex = 29;
		    this.displaySegment2.Text = "displaySegment2";
		    // 
		    // displaySegment3
		    // 
		    this.displaySegment3.BackColor = System.Drawing.Color.Black;
		    this.displaySegment3.ColorInner = System.Drawing.Color.Black;
		    this.displaySegment3.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.displaySegment3.Location = new System.Drawing.Point(73, 16);
		    this.displaySegment3.Margin = new System.Windows.Forms.Padding(0);
		    this.displaySegment3.Name = "displaySegment3";
		    this.displaySegment3.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.displaySegment3.Scale = 1F;
		    this.displaySegment3.ShowDot = true;
		    this.displaySegment3.Size = new System.Drawing.Size(32, 48);
		    this.displaySegment3.TabIndex = 30;
		    this.displaySegment3.Text = "displaySegment3";
		    // 
		    // displaySegment4
		    // 
		    this.displaySegment4.BackColor = System.Drawing.Color.Black;
		    this.displaySegment4.ColorInner = System.Drawing.Color.Black;
		    this.displaySegment4.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.displaySegment4.Location = new System.Drawing.Point(105, 16);
		    this.displaySegment4.Margin = new System.Windows.Forms.Padding(0);
		    this.displaySegment4.Name = "displaySegment4";
		    this.displaySegment4.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.displaySegment4.Scale = 1F;
		    this.displaySegment4.ShowDot = true;
		    this.displaySegment4.Size = new System.Drawing.Size(32, 48);
		    this.displaySegment4.TabIndex = 31;
		    this.displaySegment4.Text = "displaySegment4";
		    // 
		    // displaySegment5
		    // 
		    this.displaySegment5.BackColor = System.Drawing.Color.Black;
		    this.displaySegment5.ColorInner = System.Drawing.Color.Black;
		    this.displaySegment5.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.displaySegment5.Location = new System.Drawing.Point(137, 16);
		    this.displaySegment5.Margin = new System.Windows.Forms.Padding(0);
		    this.displaySegment5.Name = "displaySegment5";
		    this.displaySegment5.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.displaySegment5.Scale = 1F;
		    this.displaySegment5.ShowDot = true;
		    this.displaySegment5.Size = new System.Drawing.Size(32, 48);
		    this.displaySegment5.TabIndex = 32;
		    this.displaySegment5.Text = "displaySegment5";
		    // 
		    // displaySegment6
		    // 
		    this.displaySegment6.BackColor = System.Drawing.Color.Black;
		    this.displaySegment6.ColorInner = System.Drawing.Color.Black;
		    this.displaySegment6.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.displaySegment6.Location = new System.Drawing.Point(169, 16);
		    this.displaySegment6.Margin = new System.Windows.Forms.Padding(0);
		    this.displaySegment6.Name = "displaySegment6";
		    this.displaySegment6.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.displaySegment6.Scale = 1F;
		    this.displaySegment6.ShowDot = true;
		    this.displaySegment6.Size = new System.Drawing.Size(32, 48);
		    this.displaySegment6.TabIndex = 33;
		    this.displaySegment6.Text = "displaySegment6";
		    // 
		    // display14Segment1
		    // 
		    this.display14Segment1.BackColor = System.Drawing.Color.Black;
		    this.display14Segment1.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment1.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment1.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment1.Location = new System.Drawing.Point(0, 0);
		    this.display14Segment1.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment1.Name = "display14Segment1";
		    this.display14Segment1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment1.Scale = 1F;
		    this.display14Segment1.Segments = "000000000000000";
		    this.display14Segment1.ShowDot = true;
		    this.display14Segment1.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment1.TabIndex = 34;
		    this.display14Segment1.Text = "display14Segment1";
		    // 
		    // display14Segment2
		    // 
		    this.display14Segment2.BackColor = System.Drawing.Color.Black;
		    this.display14Segment2.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment2.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment2.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment2.Location = new System.Drawing.Point(32, 0);
		    this.display14Segment2.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment2.Name = "display14Segment2";
		    this.display14Segment2.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment2.Scale = 1F;
		    this.display14Segment2.Segments = "000000000000000";
		    this.display14Segment2.ShowDot = true;
		    this.display14Segment2.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment2.TabIndex = 35;
		    this.display14Segment2.Text = "display14Segment2";
		    // 
		    // display14Segment3
		    // 
		    this.display14Segment3.BackColor = System.Drawing.Color.Black;
		    this.display14Segment3.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment3.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment3.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment3.Location = new System.Drawing.Point(64, 0);
		    this.display14Segment3.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment3.Name = "display14Segment3";
		    this.display14Segment3.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment3.Scale = 1F;
		    this.display14Segment3.Segments = "000000000000000";
		    this.display14Segment3.ShowDot = true;
		    this.display14Segment3.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment3.TabIndex = 36;
		    this.display14Segment3.Text = "display14Segment3";
		    // 
		    // display14Segment4
		    // 
		    this.display14Segment4.BackColor = System.Drawing.Color.Black;
		    this.display14Segment4.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment4.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment4.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment4.Location = new System.Drawing.Point(96, 0);
		    this.display14Segment4.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment4.Name = "display14Segment4";
		    this.display14Segment4.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment4.Scale = 1F;
		    this.display14Segment4.Segments = "000000000000000";
		    this.display14Segment4.ShowDot = true;
		    this.display14Segment4.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment4.TabIndex = 37;
		    this.display14Segment4.Text = "display14Segment4";
		    // 
		    // display14Segment5
		    // 
		    this.display14Segment5.BackColor = System.Drawing.Color.Black;
		    this.display14Segment5.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment5.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment5.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment5.Location = new System.Drawing.Point(128, 0);
		    this.display14Segment5.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment5.Name = "display14Segment5";
		    this.display14Segment5.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment5.Scale = 1F;
		    this.display14Segment5.Segments = "000000000000000";
		    this.display14Segment5.ShowDot = true;
		    this.display14Segment5.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment5.TabIndex = 38;
		    this.display14Segment5.Text = "display14Segment5";
		    // 
		    // display14Segment6
		    // 
		    this.display14Segment6.BackColor = System.Drawing.Color.Black;
		    this.display14Segment6.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment6.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment6.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment6.Location = new System.Drawing.Point(0, 48);
		    this.display14Segment6.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment6.Name = "display14Segment6";
		    this.display14Segment6.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment6.Scale = 1F;
		    this.display14Segment6.Segments = "000000000000000";
		    this.display14Segment6.ShowDot = true;
		    this.display14Segment6.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment6.TabIndex = 39;
		    this.display14Segment6.Text = "display14Segment6";
		    // 
		    // display14Segment7
		    // 
		    this.display14Segment7.BackColor = System.Drawing.Color.Black;
		    this.display14Segment7.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment7.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment7.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment7.Location = new System.Drawing.Point(32, 48);
		    this.display14Segment7.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment7.Name = "display14Segment7";
		    this.display14Segment7.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment7.Scale = 1F;
		    this.display14Segment7.Segments = "000000000000000";
		    this.display14Segment7.ShowDot = true;
		    this.display14Segment7.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment7.TabIndex = 40;
		    this.display14Segment7.Text = "display14Segment7";
		    // 
		    // display14Segment8
		    // 
		    this.display14Segment8.BackColor = System.Drawing.Color.Black;
		    this.display14Segment8.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment8.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment8.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment8.Location = new System.Drawing.Point(64, 48);
		    this.display14Segment8.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment8.Name = "display14Segment8";
		    this.display14Segment8.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment8.Scale = 1F;
		    this.display14Segment8.Segments = "000000000000000";
		    this.display14Segment8.ShowDot = true;
		    this.display14Segment8.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment8.TabIndex = 41;
		    this.display14Segment8.Text = "display14Segment8";
		    // 
		    // display14Segment9
		    // 
		    this.display14Segment9.BackColor = System.Drawing.Color.Black;
		    this.display14Segment9.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment9.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment9.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment9.Location = new System.Drawing.Point(96, 48);
		    this.display14Segment9.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment9.Name = "display14Segment9";
		    this.display14Segment9.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment9.Scale = 1F;
		    this.display14Segment9.Segments = "000000000000000";
		    this.display14Segment9.ShowDot = true;
		    this.display14Segment9.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment9.TabIndex = 42;
		    this.display14Segment9.Text = "display14Segment9";
		    // 
		    // display14Segment10
		    // 
		    this.display14Segment10.BackColor = System.Drawing.Color.Black;
		    this.display14Segment10.ColorInner = System.Drawing.Color.Black;
		    this.display14Segment10.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14Segment10.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14Segment10.Location = new System.Drawing.Point(128, 48);
		    this.display14Segment10.Margin = new System.Windows.Forms.Padding(0);
		    this.display14Segment10.Name = "display14Segment10";
		    this.display14Segment10.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14Segment10.Scale = 1F;
		    this.display14Segment10.Segments = "000000000000000";
		    this.display14Segment10.ShowDot = true;
		    this.display14Segment10.Size = new System.Drawing.Size(32, 48);
		    this.display14Segment10.TabIndex = 43;
		    this.display14Segment10.Text = "display14Segment10";
		    // 
		    // display14SegmentLoading
		    // 
		    this.display14SegmentLoading.BackColor = System.Drawing.Color.Black;
		    this.display14SegmentLoading.ColorInner = System.Drawing.Color.Black;
		    this.display14SegmentLoading.ColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
		    this.display14SegmentLoading.ColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(254)))), ((int)(((byte)(2)))));
		    this.display14SegmentLoading.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.display14SegmentLoading.Location = new System.Drawing.Point(99, 16);
		    this.display14SegmentLoading.Margin = new System.Windows.Forms.Padding(0);
		    this.display14SegmentLoading.Name = "display14SegmentLoading";
		    this.display14SegmentLoading.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.display14SegmentLoading.Scale = 1F;
		    this.display14SegmentLoading.Segments = "100000000000000";
		    this.display14SegmentLoading.Size = new System.Drawing.Size(32, 48);
		    this.display14SegmentLoading.TabIndex = 44;
		    this.display14SegmentLoading.Text = "display14Segment11";
		    // 
		    // analogMeter1
		    // 
		    this.analogMeter1.BackColor = System.Drawing.SystemColors.Control;
		    this.analogMeter1.ColorArrow = System.Drawing.Color.Teal;
		    this.analogMeter1.ColorLine = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
		    this.analogMeter1.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.analogMeter1.Location = new System.Drawing.Point(38, 16);
		    this.analogMeter1.Name = "analogMeter1";
		    this.analogMeter1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.analogMeter1.Parts = 11;
		    this.analogMeter1.Size = new System.Drawing.Size(84, 66);
		    this.analogMeter1.TabIndex = 45;
		    this.analogMeter1.Text = "analogMeter1 {0:0.00}";
		    this.analogMeter1.Value = 0.5F;
		    // 
		    // analogMeter2
		    // 
		    this.analogMeter2.ColorArrow = System.Drawing.Color.Teal;
		    this.analogMeter2.ColorLine = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
		    this.analogMeter2.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.analogMeter2.Location = new System.Drawing.Point(204, 16);
		    this.analogMeter2.Name = "analogMeter2";
		    this.analogMeter2.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.analogMeter2.Parts = 11;
		    this.analogMeter2.Size = new System.Drawing.Size(145, 48);
		    this.analogMeter2.TabIndex = 46;
		    this.analogMeter2.Text = "analogMeter2";
		    this.analogMeter2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		    this.analogMeter2.Value = 0.4F;
		    // 
		    // switch1
		    // 
		    this.switch1.Location = new System.Drawing.Point(134, 16);
		    this.switch1.Name = "switch1";
		    this.switch1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.switch1.Size = new System.Drawing.Size(32, 48);
		    this.switch1.TabIndex = 47;
		    // 
		    // lcdDisplay1
		    // 
		    this.lcdDisplay1.Background = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(173)))), ((int)(((byte)(52)))));
		    this.lcdDisplay1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("lcdDisplay1.BackgroundImage")));
		    this.lcdDisplay1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		    this.lcdDisplay1.BlockColorOff = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(159)))), ((int)(((byte)(47)))));
		    this.lcdDisplay1.BlockColorOn = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(63)))), ((int)(((byte)(48)))));
		    this.lcdDisplay1.Cols = 14;
		    this.lcdDisplay1.Dock = System.Windows.Forms.DockStyle.Fill;
		    this.lcdDisplay1.FlatStyle = VisBox.VisElement.VisFlatStyle.Collapsed;
		    this.lcdDisplay1.Location = new System.Drawing.Point(6, 39);
		    this.lcdDisplay1.Name = "lcdDisplay1";
		    this.lcdDisplay1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.lcdDisplay1.Rows = 2;
		    this.lcdDisplay1.Size = new System.Drawing.Size(346, 85);
		    this.lcdDisplay1.TabIndex = 49;
		    this.lcdDisplay1.Text = "Test";
		    // 
		    // button1
		    // 
		    this.button1.Dock = System.Windows.Forms.DockStyle.Right;
		    this.button1.Location = new System.Drawing.Point(252, 0);
		    this.button1.Name = "button1";
		    this.button1.Size = new System.Drawing.Size(94, 20);
		    this.button1.TabIndex = 50;
		    this.button1.Text = "Print on screen";
		    this.button1.UseVisualStyleBackColor = true;
		    this.button1.Click += new System.EventHandler(this.Button1Click);
		    // 
		    // textBox1
		    // 
		    this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		    this.textBox1.Location = new System.Drawing.Point(0, 0);
		    this.textBox1.Name = "textBox1";
		    this.textBox1.Size = new System.Drawing.Size(252, 20);
		    this.textBox1.TabIndex = 51;
		    // 
		    // plot1
		    // 
		    axisLimits3.AutoscaleMargin = 0F;
		    axisLimits3.Max = 200D;
		    axisLimits3.Min = 0D;
		    this.plot1.AxisLimitsX = axisLimits3;
		    axisLimits4.Autoscale = true;
		    axisLimits4.AutoscaleMargin = 0F;
		    axisLimits4.Max = 0D;
		    axisLimits4.Min = 0D;
		    this.plot1.AxisLimitsY = axisLimits4;
		    axisMargin2.Bottom = 0;
		    axisMargin2.Left = 0;
		    axisMargin2.Right = 0;
		    axisMargin2.Top = 0;
		    this.plot1.AxisMargin = axisMargin2;
		    this.plot1.BackColor = System.Drawing.Color.Gainsboro;
		    this.plot1.BackgroundColor = System.Drawing.Color.Bisque;
		    this.plot1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("plot1.BackgroundImage")));
		    this.plot1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		    this.plot1.BorderWidth = 1F;
		    this.plot1.ColorInner = System.Drawing.Color.Bisque;
		    this.plot1.FlatStyle = VisBox.VisElement.VisFlatStyle.Collapsed;
		    this.plot1.Location = new System.Drawing.Point(128, 16);
		    this.plot1.Name = "plot1";
		    this.plot1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.plot1.Size = new System.Drawing.Size(231, 115);
		    this.plot1.TabIndex = 52;
		    this.plot1.Text = "plot1";
		    this.plot1.TitleColor = System.Drawing.Color.Black;
		    this.plot1.TitleFont = new System.Drawing.Font("Arial", 10F);
		    // 
		    // txtBxPlotMarker
		    // 
		    this.txtBxPlotMarker.Location = new System.Drawing.Point(80, 88);
		    this.txtBxPlotMarker.Name = "txtBxPlotMarker";
		    this.txtBxPlotMarker.Size = new System.Drawing.Size(42, 20);
		    this.txtBxPlotMarker.TabIndex = 53;
		    this.txtBxPlotMarker.TextChanged += new System.EventHandler(this.TxtBxPlotMarkerTextChanged);
		    // 
		    // zipBar7
		    // 
		    this.zipBar7.BorderWidth = 2F;
		    this.zipBar7.Fix2Nearby = true;
		    this.zipBar7.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.zipBar7.LayoutDirection = VisBox.VisElement.Direction.Vertical;
		    this.zipBar7.Location = new System.Drawing.Point(6, 16);
		    this.zipBar7.Name = "zipBar7";
		    this.zipBar7.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.zipBar7.Parts = 16;
		    this.zipBar7.Size = new System.Drawing.Size(23, 123);
		    this.zipBar7.TabIndex = 54;
		    this.zipBar7.Text = null;
		    // 
		    // treeDetailsView1
		    // 
		    treeDetailsViewColumnItem4.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewColumnItem4.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewColumnItem4.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewColumnItem4.Text = "Name";
		    treeDetailsViewColumnItem4.Width = 75;
		    treeDetailsViewColumnItem5.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewColumnItem5.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewColumnItem5.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewColumnItem5.Text = "Type";
		    treeDetailsViewColumnItem5.Width = 75;
		    treeDetailsViewColumnItem6.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewColumnItem6.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewColumnItem6.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewColumnItem6.Text = "Comment";
		    treeDetailsViewColumnItem6.Width = 150;
		    this.treeDetailsView1.Columns.Add(treeDetailsViewColumnItem4);
		    this.treeDetailsView1.Columns.Add(treeDetailsViewColumnItem5);
		    this.treeDetailsView1.Columns.Add(treeDetailsViewColumnItem6);
		    this.treeDetailsView1.Dock = System.Windows.Forms.DockStyle.Fill;
		    this.treeDetailsView1.Location = new System.Drawing.Point(3, 16);
		    this.treeDetailsView1.Name = "treeDetailsView1";
		    treeDetailsViewItem5.Collapsed = false;
		    treeDetailsViewItem5.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewItem5.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewItem6.Collapsed = false;
		    treeDetailsViewItem6.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewItem6.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewItem6.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem6.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewSubItem6.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewSubItem6.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem6.Text = "uint16_t";
		    treeDetailsViewItem6.Subitems.Add(treeDetailsViewSubItem6);
		    treeDetailsViewItem6.Text = "Sync";
		    treeDetailsViewItem7.Collapsed = false;
		    treeDetailsViewItem7.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewItem7.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewItem7.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem7.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewSubItem7.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewSubItem7.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem7.Text = "uint16_t";
		    treeDetailsViewItem7.Subitems.Add(treeDetailsViewSubItem7);
		    treeDetailsViewItem7.Text = "MsgId";
		    treeDetailsViewItem8.Collapsed = false;
		    treeDetailsViewItem8.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewItem8.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewItem8.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem8.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewSubItem8.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewSubItem8.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem8.Text = "uint32_t";
		    treeDetailsViewItem8.Subitems.Add(treeDetailsViewSubItem8);
		    treeDetailsViewItem8.Text = "Flags";
		    treeDetailsViewItem5.Nodes.Add(treeDetailsViewItem6);
		    treeDetailsViewItem5.Nodes.Add(treeDetailsViewItem7);
		    treeDetailsViewItem5.Nodes.Add(treeDetailsViewItem8);
		    treeDetailsViewItem5.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem9.Font = new System.Drawing.Font("Arial", 10F);
		    treeDetailsViewSubItem9.ForeColor = System.Drawing.Color.Black;
		    treeDetailsViewSubItem9.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem9.Text = null;
		    treeDetailsViewSubItem10.Font = new System.Drawing.Font("Consolas", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(238)));
		    treeDetailsViewSubItem10.ForeColor = System.Drawing.Color.SteelBlue;
		    treeDetailsViewSubItem10.SelectedBackColor = System.Drawing.Color.Gainsboro;
		    treeDetailsViewSubItem10.Text = "This is a header";
		    treeDetailsViewItem5.Subitems.Add(treeDetailsViewSubItem9);
		    treeDetailsViewItem5.Subitems.Add(treeDetailsViewSubItem10);
		    treeDetailsViewItem5.Text = "Header";
		    this.treeDetailsView1.Nodes.Add(treeDetailsViewItem5);
		    this.treeDetailsView1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.treeDetailsView1.Size = new System.Drawing.Size(359, 238);
		    this.treeDetailsView1.TabIndex = 56;
		    this.treeDetailsView1.Text = "TreeDetailsView1";
		    this.treeDetailsView1.TreeLine = null;
		    this.treeDetailsView1.Paint += new System.Windows.Forms.PaintEventHandler(this.TreeDetailsView1Paint);
		    // 
		    // lblPlotDataCursor
		    // 
		    this.lblPlotDataCursor.Location = new System.Drawing.Point(38, 111);
		    this.lblPlotDataCursor.Name = "lblPlotDataCursor";
		    this.lblPlotDataCursor.Size = new System.Drawing.Size(84, 20);
		    this.lblPlotDataCursor.TabIndex = 58;
		    this.lblPlotDataCursor.Text = "label4";
		    // 
		    // grpBxLcdDisplay
		    // 
		    this.grpBxLcdDisplay.Controls.Add(this.lcdDisplay1);
		    this.grpBxLcdDisplay.Controls.Add(this.panel1);
		    this.grpBxLcdDisplay.Location = new System.Drawing.Point(6, 359);
		    this.grpBxLcdDisplay.Name = "grpBxLcdDisplay";
		    this.grpBxLcdDisplay.Padding = new System.Windows.Forms.Padding(6, 3, 6, 6);
		    this.grpBxLcdDisplay.Size = new System.Drawing.Size(358, 130);
		    this.grpBxLcdDisplay.TabIndex = 61;
		    this.grpBxLcdDisplay.TabStop = false;
		    this.grpBxLcdDisplay.Text = "LCDDisplay 14x02";
		    // 
		    // panel1
		    // 
		    this.panel1.Controls.Add(this.textBox1);
		    this.panel1.Controls.Add(this.button1);
		    this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
		    this.panel1.Location = new System.Drawing.Point(6, 16);
		    this.panel1.Name = "panel1";
		    this.panel1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 3);
		    this.panel1.Size = new System.Drawing.Size(346, 23);
		    this.panel1.TabIndex = 0;
		    // 
		    // grpBxKnob
		    // 
		    this.grpBxKnob.Controls.Add(this.p7SegmentDisplayArray);
		    this.grpBxKnob.Controls.Add(this.controlKnob1);
		    this.grpBxKnob.Controls.Add(this.switch1);
		    this.grpBxKnob.Controls.Add(this.display14SegmentLoading);
		    this.grpBxKnob.Location = new System.Drawing.Point(189, 177);
		    this.grpBxKnob.Name = "grpBxKnob";
		    this.grpBxKnob.Size = new System.Drawing.Size(175, 176);
		    this.grpBxKnob.TabIndex = 62;
		    this.grpBxKnob.TabStop = false;
		    this.grpBxKnob.Text = "Knob, Switch and 14 seg display";
		    // 
		    // p7SegmentDisplayArray
		    // 
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment1);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment2);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment3);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment10);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment9);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment4);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment8);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment7);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment5);
		    this.p7SegmentDisplayArray.Controls.Add(this.display14Segment6);
		    this.p7SegmentDisplayArray.Location = new System.Drawing.Point(6, 70);
		    this.p7SegmentDisplayArray.Name = "p7SegmentDisplayArray";
		    this.p7SegmentDisplayArray.Size = new System.Drawing.Size(163, 98);
		    this.p7SegmentDisplayArray.TabIndex = 63;
		    // 
		    // grpBxSliders
		    // 
		    this.grpBxSliders.Controls.Add(this.zipBar10);
		    this.grpBxSliders.Controls.Add(this.zipBar3);
		    this.grpBxSliders.Controls.Add(this.zipBar4);
		    this.grpBxSliders.Controls.Add(this.zipBar5);
		    this.grpBxSliders.Controls.Add(this.zipBar6);
		    this.grpBxSliders.Controls.Add(this.label2);
		    this.grpBxSliders.Controls.Add(this.zipBar7);
		    this.grpBxSliders.Location = new System.Drawing.Point(6, 177);
		    this.grpBxSliders.Name = "grpBxSliders";
		    this.grpBxSliders.Size = new System.Drawing.Size(177, 176);
		    this.grpBxSliders.TabIndex = 63;
		    this.grpBxSliders.TabStop = false;
		    this.grpBxSliders.Text = "ZipBar";
		    // 
		    // grpBxLampsBtns
		    // 
		    this.grpBxLampsBtns.Controls.Add(this.lamp1);
		    this.grpBxLampsBtns.Controls.Add(this.lamp3);
		    this.grpBxLampsBtns.Controls.Add(this.pushButton1);
		    this.grpBxLampsBtns.Controls.Add(this.pushButton2);
		    this.grpBxLampsBtns.Controls.Add(this.lamp4);
		    this.grpBxLampsBtns.Controls.Add(this.lamp2);
		    this.grpBxLampsBtns.Controls.Add(this.pushButton6);
		    this.grpBxLampsBtns.Controls.Add(this.pushButton3);
		    this.grpBxLampsBtns.Controls.Add(this.pushButton7);
		    this.grpBxLampsBtns.Controls.Add(this.pushButton8);
		    this.grpBxLampsBtns.Location = new System.Drawing.Point(6, 3);
		    this.grpBxLampsBtns.Name = "grpBxLampsBtns";
		    this.grpBxLampsBtns.Size = new System.Drawing.Size(358, 92);
		    this.grpBxLampsBtns.TabIndex = 64;
		    this.grpBxLampsBtns.TabStop = false;
		    this.grpBxLampsBtns.Text = "Lamp and push button";
		    // 
		    // grpBxPlot
		    // 
		    this.grpBxPlot.Controls.Add(this.label1);
		    this.grpBxPlot.Controls.Add(this.lblPlotDataCursor);
		    this.grpBxPlot.Controls.Add(this.plot1);
		    this.grpBxPlot.Controls.Add(this.zipBar2);
		    this.grpBxPlot.Controls.Add(this.analogMeter1);
		    this.grpBxPlot.Controls.Add(this.txtBxPlotMarker);
		    this.grpBxPlot.Location = new System.Drawing.Point(370, 351);
		    this.grpBxPlot.Name = "grpBxPlot";
		    this.grpBxPlot.Size = new System.Drawing.Size(365, 138);
		    this.grpBxPlot.TabIndex = 65;
		    this.grpBxPlot.TabStop = false;
		    this.grpBxPlot.Text = "Plot with AnalogMeter";
		    // 
		    // label1
		    // 
		    this.label1.Location = new System.Drawing.Point(38, 88);
		    this.label1.Name = "label1";
		    this.label1.Size = new System.Drawing.Size(44, 20);
		    this.label1.TabIndex = 66;
		    this.label1.Text = "Marker:";
		    this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		    // 
		    // grpBxSegmentDisplay
		    // 
		    this.grpBxSegmentDisplay.Controls.Add(this.displaySegment1);
		    this.grpBxSegmentDisplay.Controls.Add(this.displaySegment2);
		    this.grpBxSegmentDisplay.Controls.Add(this.displaySegment3);
		    this.grpBxSegmentDisplay.Controls.Add(this.displaySegment4);
		    this.grpBxSegmentDisplay.Controls.Add(this.displaySegment5);
		    this.grpBxSegmentDisplay.Controls.Add(this.displaySegment6);
		    this.grpBxSegmentDisplay.Controls.Add(this.analogMeter2);
		    this.grpBxSegmentDisplay.Location = new System.Drawing.Point(6, 101);
		    this.grpBxSegmentDisplay.Name = "grpBxSegmentDisplay";
		    this.grpBxSegmentDisplay.Size = new System.Drawing.Size(358, 70);
		    this.grpBxSegmentDisplay.TabIndex = 66;
		    this.grpBxSegmentDisplay.TabStop = false;
		    this.grpBxSegmentDisplay.Text = "7 segment display with AnalogMeter";
		    // 
		    // grpBxBar
		    // 
		    this.grpBxBar.Controls.Add(this.bar1);
		    this.grpBxBar.Controls.Add(this.zipBar1);
		    this.grpBxBar.Location = new System.Drawing.Point(370, 266);
		    this.grpBxBar.Margin = new System.Windows.Forms.Padding(6, 3, 6, 6);
		    this.grpBxBar.Name = "grpBxBar";
		    this.grpBxBar.Padding = new System.Windows.Forms.Padding(6, 3, 6, 6);
		    this.grpBxBar.Size = new System.Drawing.Size(365, 77);
		    this.grpBxBar.TabIndex = 67;
		    this.grpBxBar.TabStop = false;
		    this.grpBxBar.Text = "Bar";
		    // 
		    // grpBxTreeDetailsView
		    // 
		    this.grpBxTreeDetailsView.Controls.Add(this.treeDetailsView1);
		    this.grpBxTreeDetailsView.Location = new System.Drawing.Point(370, 3);
		    this.grpBxTreeDetailsView.Name = "grpBxTreeDetailsView";
		    this.grpBxTreeDetailsView.Size = new System.Drawing.Size(365, 257);
		    this.grpBxTreeDetailsView.TabIndex = 68;
		    this.grpBxTreeDetailsView.TabStop = false;
		    this.grpBxTreeDetailsView.Text = "TreeDetailsView";
		    // 
		    // controlKnob1
		    // 
		    this.controlKnob1.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
		    this.controlKnob1.Location = new System.Drawing.Point(6, 16);
		    this.controlKnob1.Name = "controlKnob1";
		    this.controlKnob1.Offset = 0.5F;
		    this.controlKnob1.PaddingInner = new System.Windows.Forms.Padding(0);
		    this.controlKnob1.Size = new System.Drawing.Size(90, 48);
		    this.controlKnob1.TabIndex = 48;
		    this.controlKnob1.Text = "{0:F3}";
		    this.controlKnob1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		    // 
		    // MainForm
		    // 
		    this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
		    this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		    this.BackColor = System.Drawing.SystemColors.Control;
		    this.ClientSize = new System.Drawing.Size(743, 496);
		    this.Controls.Add(this.grpBxTreeDetailsView);
		    this.Controls.Add(this.grpBxBar);
		    this.Controls.Add(this.grpBxSegmentDisplay);
		    this.Controls.Add(this.grpBxPlot);
		    this.Controls.Add(this.grpBxLampsBtns);
		    this.Controls.Add(this.grpBxSliders);
		    this.Controls.Add(this.grpBxKnob);
		    this.Controls.Add(this.grpBxLcdDisplay);
		    this.Location = new System.Drawing.Point(200, 100);
		    this.Name = "MainForm";
		    this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		    this.Text = "tester";
		    this.Load += new System.EventHandler(this.MainFormLoad);
		    this.grpBxLcdDisplay.ResumeLayout(false);
		    this.panel1.ResumeLayout(false);
		    this.panel1.PerformLayout();
		    this.grpBxKnob.ResumeLayout(false);
		    this.p7SegmentDisplayArray.ResumeLayout(false);
		    this.grpBxSliders.ResumeLayout(false);
		    this.grpBxLampsBtns.ResumeLayout(false);
		    this.grpBxPlot.ResumeLayout(false);
		    this.grpBxPlot.PerformLayout();
		    this.grpBxSegmentDisplay.ResumeLayout(false);
		    this.grpBxBar.ResumeLayout(false);
		    this.grpBxTreeDetailsView.ResumeLayout(false);
		    this.ResumeLayout(false);

		}
	}
}
