/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 22.12.2022
 * Time: 08:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VisBox {
    
    public partial class Plot : VisElement {
        public delegate void RequiredRefreshEvent(object sender);
        public RequiredRefreshEvent RequiredRefresh;
        
        private Grid _gridX = new Grid();
        [Category("VisBox")]
        public Grid gridX {
            get { return _gridX; }
            set { _gridX = value; ConnectMarkerRequestRefresh(_gridX); }
        }
        
        private Grid _gridY = new Grid();
        [Category("VisBox")]
        public Grid gridY {
            get { return _gridY; }
            set { _gridY = value; ConnectMarkerRequestRefresh(_gridY); }
        }
        
        private Grid _gridXminor = new Grid();
        [Category("VisBox")]
        public Grid gridXminor {
            get { return _gridXminor; }
            set { _gridXminor = value; ConnectMarkerRequestRefresh(_gridXminor); }
        }
        
        
        private Grid _gridYminor = new Grid();
        [Category("VisBox")]
        public Grid gridYminor {
            get { return _gridYminor; }
            set { _gridYminor = value; ConnectMarkerRequestRefresh(_gridYminor); }
        }
        
        double _drawScaleX = 1;
        double _drawScaleY = 1;
        double _drawDeltaX = 1;
        double _drawDeltaY = 1;
        Rectangle canvas;
        Bitmap bmp;
        
        
        [NonSerialized]
        [TypeConverter(typeof(CollectionConverter))]
        public List<Series> Series = new List<Series>();
        
        private AxisLimits _axisLimitsX = new AxisLimits();
        [Category("VisBox")]
        public AxisLimits AxisLimitsX {
            get { return _axisLimitsX; }
            set { _axisLimitsX = value; ConnectMarkerRequestRefresh(_axisLimitsX); }
        }
        
        private AxisLimits _axisLimitsY = new AxisLimits();
        [Category("VisBox")]
        public AxisLimits AxisLimitsY {
            get { return _axisLimitsY; }
            set { _axisLimitsY = value; ConnectMarkerRequestRefresh(_axisLimitsY); }
        }
        
        private AxisMargin _axisMarginLast = new AxisMargin(0, 0, 0, 0);
        private AxisMargin _axisMargin = new AxisMargin();
        [Category("VisBox")]
        [Browsable(true)]
        [Description("Used during AxisLimits Autoscale option is set. Adds given value as % of |max - min| values to axis limits")]
        public AxisMargin AxisMargin {
            get { return _axisMargin; }
            set {
                _axisMargin = value;
                UpdateCanvasSize();
                ConnectMarkerRequestRefresh(_axisMargin); 
            }
        }
        
        
        [Category("VisBox")]
        [Browsable(true)]
        [Description("Just a background color")]
        public Color BackgroundColor {
            get { return base.ColorInner; }
            set { base.ColorInner = value; requiredRefresh(base.ColorInner); }
        }
        
        
        
        private static Bitmap _bmp = new Bitmap(10, 10);
        private static Graphics _gr = Graphics.FromImage( _bmp );
        private SizeF GetTitleSize() {
            SizeF size = _gr.MeasureString(_title, _titleFont, PointF.Empty, StringFormat.GenericTypographic);
            size.Height += 1;
            return size;
        }
        SizeF _titleSize = new SizeF(0, 0);
        
        private string _title = "";
        [Category("VisBox")]
        [Browsable(true)]
        [Description("Plot title")]
        [DefaultValue(typeof(String), "")]
        public string Title {
            get { return _title; }
            set {
                _title = value;
                _titleSize = GetTitleSize();
                UpdateCanvasSize();
                requiredRefresh(_title);
            }
        }
        
        private Font _titleFont = new Font( "Arial", 10 );
        [Category("VisBox")]
        [Browsable(true)]
        [Description("Plot title's font")]
        public Font TitleFont {
            get { return _titleFont; }
            set {
                _titleFont = value;
                _titleSize = GetTitleSize();
                UpdateCanvasSize();
                requiredRefresh(_titleFont);
            }
        }
        
        private static Color _titleColorDefault = Color.Black;
        [NonSerialized]
        public Brush TitleBrush = new SolidBrush(_titleColorDefault);
        
        private Color _titleColor = _titleColorDefault;
        [Category("VisBox")]
        [Browsable(true)]
        [Description("Plot title's color")]
        [DefaultValue(typeof(Color), "Color.Black")]
        public Color TitleColor {
            get { return _titleColor; }
            set {
                _titleColor = value;
                TitleBrush = new SolidBrush( _titleColor );
                requiredRefresh(_titleColor);
            }
        }
        
        
        protected List<PlotCursor> _cursors = new List<PlotCursor>();
        [Category("VisBox")]
        public List<PlotCursor> Cursors {
            get { return _cursors; }
            set { _cursors = value; }
        }
        
        
        private StringFormat _titleStrFormat = new StringFormat();
        private PropEditor _propEditor = new PropEditor();
        
        public Plot() {
            _titleStrFormat.Alignment = StringAlignment.Center;
            InitializeComponent();
            
            Init();
        }
        
        void ConnectEventsOfRequiredRefresh() {
            _axisLimitsX.RequiredRefresh += requiredRefresh;
            _axisLimitsY.RequiredRefresh += requiredRefresh;
            _axisMargin.RequiredRefresh += requiredRefresh;
            _gridX.RequiredRefresh += requiredRefresh;
            _gridXminor.RequiredRefresh += requiredRefresh;
            _gridY.RequiredRefresh += requiredRefresh;
            _gridYminor.RequiredRefresh += requiredRefresh;
        }
        
        bool _requiredRefreshByChartParts = false;        
        void requiredRefresh(object sender) {
            if ( RequiredRefresh != null ) { RequiredRefresh( sender ); }
            _requiredRefreshByChartParts = true;
        }
        
        protected override void Internal_FlatStyleChanged() {
            UpdateCanvasSize();
        }
        
        void PlotResize(object sender, EventArgs e) {
            Init();
        }
        
        
        private void UpdateCanvasSize() {
            try {
                canvas = GetInnerSpace2Draw();
                /* Update Canvas with axisMargins */
                canvas.X += _axisMargin.Left;
                canvas.Y += _axisMargin.Top;
                
                canvas.Width -= ( _axisMargin.Left + _axisMargin.Right );
                canvas.Height -= ( _axisMargin.Top + _axisMargin.Bottom );
                
                if ( _title.Length > 0 ) {
                    canvas.Y += (int)_titleSize.Height;
                    canvas.Height -= (int)(_titleSize.Height);
                }
                
                bmp = new Bitmap( canvas.Width, canvas.Height );
            } catch {}
        }
        
        
        public void Init() {
            UpdateCanvasSize();
            gridYminor.Pen = new Pen( Color.Gray );
            gridYminor.Pen.DashPattern = new float[]{1, 1};
            gridY.GridOn = true;
            gridX.GridOn = true;
        }
        
        
        void ConnectMarkerRequestRefresh( PlotComponentBase sneder ) {
            if ( sneder != null ) {
                sneder.RequiredRefresh += HandleRequiredRefreshEvent;
            }
        }
        
        void HandleRequiredRefreshEvent(object sender) {
            requiredRefresh(sender);
        }
        
        
        public void AddSeries(ref Series newSeries) {
            Series.Add(newSeries);
            newSeries.RequiredRefresh += requiredRefresh;
        }
        
        
        public void CalculateDrawScaler() {
            _drawDeltaX = AxisLimitsX.Max - AxisLimitsX.Min;
            _drawDeltaY = AxisLimitsY.Max - AxisLimitsY.Min;
            
            if( _drawDeltaX == 0 ) { _drawDeltaX = 1; }
            if( _drawDeltaY == 0 ) { _drawDeltaY = 1; }
            
            _drawScaleX = canvas.Width/_drawDeltaX;
            _drawScaleY = canvas.Height/_drawDeltaY;
        }
        
        public void GetSeriesLimits() {
            if( AxisLimitsX.Autoscale ) {
                if(Series.Count > 0) {
                    if( Series[0].dataX.Count > 0 ) {
                        AxisLimitsX.Min = Series[0].dataX[0];
                        AxisLimitsX.Max = AxisLimitsX.Min;
                    }
                }
                foreach( Series ser in Series ) {
                    for( int i = 0; i < ser.dataX.Count; i++ ) {
                        if( ser.dataX[i] < AxisLimitsX.Min ) { AxisLimitsX.Min = ser.dataX[i]; }
                        if( ser.dataX[i] > AxisLimitsX.Max ) { AxisLimitsX.Max = ser.dataX[i]; }
                    }
                }
                
                float autoScaleMargin = AxisLimitsX.AutoscaleMargin;
                if( (int)AxisLimitsX.Min == (int)AxisLimitsX.Max ) {
                    autoScaleMargin = 0.1f;
                }
                
                if ( ( autoScaleMargin > 0.0f ) && ( autoScaleMargin <= 1.0f ) ) {
                    double dX = AxisLimitsX.Max - AxisLimitsX.Min;
                    if ( dX == 0 ) { dX = 1f; }
                    AxisLimitsX.Min -= dX*autoScaleMargin;
                    AxisLimitsX.Max += dX*autoScaleMargin;
                }
                
                double deltaX = AxisLimitsX.Max - AxisLimitsX.Min;
                AxisLimitsX.Min -= deltaX*AxisMargin.Left;
                AxisLimitsX.Max += deltaX*AxisMargin.Right;
            }
            
            if( AxisLimitsY.Autoscale ) {
                if(Series.Count > 0) {
                    if( Series[0].dataY.Count > 0 ) {
                        AxisLimitsY.Min = Series[0].dataY[0];
                        AxisLimitsY.Max = AxisLimitsY.Min;
                    }
                }
                foreach( Series ser in Series ) {
                    for( int i = 0; i < ser.dataX.Count; i++ ) {
                        if( ser.dataY[i] < AxisLimitsY.Min ) { AxisLimitsY.Min = ser.dataY[i]; }
                        if( ser.dataY[i] > AxisLimitsY.Max ) { AxisLimitsY.Max = ser.dataY[i]; }
                    }
                }
                
                float autoScaleMargin = AxisLimitsY.AutoscaleMargin;
                if( (int)AxisLimitsY.Min == (int)AxisLimitsY.Max ) {
                    autoScaleMargin = 0.1f;
                }
                
                if ( ( autoScaleMargin > 0.0f ) && ( autoScaleMargin <= 1.0f ) ) {
                    double dY = AxisLimitsY.Max - AxisLimitsY.Min;
                    if ( dY == 0 ) { dY = 1f; }
                    AxisLimitsY.Min -= dY*autoScaleMargin;
                    AxisLimitsY.Max += dY*autoScaleMargin;
                }
                
                double deltaY = AxisLimitsY.Max - AxisLimitsY.Min;
                AxisLimitsY.Min -= deltaY*AxisMargin.Bottom;
                AxisLimitsY.Max += deltaY*AxisMargin.Top;
            }
            
        }
        
        public void Draw() {
            DrawForced( false );
        }
        Bitmap _bmpBase = null;
        public bool DrawForced(bool forceFullRefresh = false) {
            bool usedPredrawings = false;
            Graphics gr = Graphics.FromImage( bmp );
            
            if ( ( _requiredRefreshByChartParts || forceFullRefresh ) || ( _bmpBase == null ) ) {
                _requiredRefreshByChartParts = false;
                GetSeriesLimits();
                CalculateDrawScaler();
                
                gr.Clear( _colorInner );
                gr.DrawRectangle(new Pen(Color.Gray), 0, 0, canvas.Width - 1, canvas.Height - 1);
                
                DrawSeries(ref gr);
                DrawMarkers(ref gr);
                DrawGrid(ref gr);
                _bmpBase = (Bitmap)bmp.Clone();
            } else {
                gr.DrawImage( _bmpBase, 0, 0 );
                usedPredrawings = true;
            }
            
            DrawCursors( ref gr );
            
            Refresh();
            return usedPredrawings;
        }
        
        private void DrawCursors(ref Graphics gr) {
            if ( _cursors == null ) { return; }
            if ( _cursors.Count == 0 ) { return; }
            
            foreach ( PlotCursor cursor in _cursors ) {
                cursor.DrawCursor( ref gr, canvas, AxisLimitsX, AxisLimitsY );
            }
        }
        
        public void DrawSeries(ref Graphics gr) {
            foreach( Series ser in Series ) {
                if( ser.dataX.Count != ser.dataY.Count ) {
                    throw new Exception("Length of two vectors are not equal!");
                }
                
                ser.DrawSeries(ref gr, _drawScaleX, _drawScaleY, AxisLimitsX.Min, AxisLimitsX.Max, AxisLimitsY.Min, canvas.Height);
            }
        }
        
        public void DrawMarkers(ref Graphics gr) {
            foreach( Series ser in Series ) {
                if( ser.dataX.Count != ser.dataY.Count ) {
                    throw new Exception("Length of two vectors are not equal!");
                }
                
                ser.DrawMarkers(ref gr, _drawScaleX, _drawScaleY, AxisLimitsX.Min, AxisLimitsX.Max, AxisLimitsY.Min, canvas.Height);
            }
        }
        
        public void DrawGrid(ref Graphics gr) {
            DrawGridY(ref gr);
            DrawGridX(ref gr);
            
        }
        
        private Font _gridFont = new Font("Arial",  10);
        public void DrawGridY(ref Graphics gr) {
            double drawY = 0;
            double drawX = 0;
            
            if( !gridY.GridOn ) { return; }
            if(gridY.Dots == null) { return; }
            
            if ( gridY.Autoscale || ( gridY.Dots.Count == 0 ) ) {
                gridY.Dots.Clear();
                gridY.ReCalculateGrid(AxisLimitsY.Min, AxisLimitsY.Max);
            }
            
            if( gridYminor.GridOn ) {
                if ( gridYminor.Autoscale || ( gridYminor.Dots.Count == 0 ) ) {
                    gridYminor.Dots.Clear();
                    gridYminor.ReCalculateGrid(AxisLimitsY.Min, AxisLimitsY.Max, gridYminor.ScaleFactor);
                }
            }
            
            drawX = 0;
            
            if( gridYminor.GridOn ) {
                // Plot Y minor grid
                foreach( GridDot gDot in gridYminor.Dots ) {
                    // Draw major grid lines
                    drawY = canvas.Height - (gDot.Value - AxisLimitsY.Min) * _drawScaleY;
                    gr.DrawLine( gridYminor.Pen, (int)drawX, (int)drawY, canvas.Width, (int)drawY );
                    if( gridYminor.ShowLables ) {
                        gr.DrawString(gDot.Name, _gridFont, gridYminor.LabelBrush, 0, (int)drawY - 8);
                    }
                }
            }
            
            // Plot Y major grid
            foreach( GridDot gDot in gridY.Dots ) {
                // Draw major grid lines
                drawY = canvas.Height - (gDot.Value - AxisLimitsY.Min) * _drawScaleY;
                gr.DrawLine( gridY.Pen, (int)drawX, (int)drawY, canvas.Width, (int)drawY );
                if( gridY.ShowLables ) {
                    gr.DrawString(gDot.Name, _gridFont, gridY.LabelBrush, 0, (int)drawY - 8);
                }
            }
        }
        
        public void DrawGridX(ref Graphics gr) {
            double drawY = 0;
            double drawX = 0;
            
            if( !gridX.GridOn ) { return; }
            if(gridX.Dots == null) { return; }
            
            if ( gridX.Autoscale || ( gridX.Dots.Count == 0 ) ) {
                gridX.Dots.Clear();
                gridX.ReCalculateGrid(AxisLimitsX.Min, AxisLimitsX.Max);
            }
            
            if( gridXminor.GridOn ) {
                if ( gridXminor.Autoscale || ( gridXminor.Dots.Count == 0 ) ) {
                    gridXminor.Dots.Clear();
                    gridXminor.ReCalculateGrid(AxisLimitsX.Min, AxisLimitsX.Max, gridXminor.ScaleFactor);
                }
            }
            
            drawY = 0;
            StringFormat strFrmtX = new StringFormat();
            strFrmtX.Alignment = StringAlignment.Center;
            if( gridXminor.GridOn ) {
                // Plot X minor grid
                foreach( GridDot gDot in gridXminor.Dots ) {
                    // Draw major grid lines
                    drawX = (gDot.Value - AxisLimitsX.Min) * _drawScaleX;
                    gr.DrawLine( gridYminor.Pen, (int)drawX, (int)drawY, (int)drawX, canvas.Height );
                    if( gridXminor.ShowLables ) {
                        gr.DrawString(gDot.Name, _gridFont, gridXminor.LabelBrush, (int)drawX, 8, strFrmtX);
                    }
                }
            }
            
            // Plot X major grid
            foreach( GridDot gDot in gridX.Dots ) {
                // Draw major grid lines
                drawX = (gDot.Value - AxisLimitsX.Min) * _drawScaleX;
                gr.DrawLine( gridX.Pen, (int)drawX, (int)drawY, (int)drawX, canvas.Height );
                if( gridX.ShowLables ) {
                    gr.DrawString(gDot.Name, _gridFont, gridX.LabelBrush, (int)drawX, 8, strFrmtX);
                }
            }
        }
        
        
        void PlotPaint(object sender, PaintEventArgs e) {
            if ( _title != null ) {
                if ( _title.Length > 0 ) { 
                   e.Graphics.DrawString( _title, _titleFont, TitleBrush, Width/2, _axisMargin.Top, _titleStrFormat );
                }
            }
            e.Graphics.DrawImage( bmp, canvas.X + _axisMargin.Left, canvas.Y + _axisMargin.Top );
        }
        
        
        
        void PlotMouseUp ( object sender, MouseEventArgs e ) {
            if ( e.Button == MouseButtons.Right ) {
                ctxMenuStrip.Show( this, this.PointToClient( MousePosition ), ToolStripDropDownDirection.Left );
            }
        }
        
        
        void ShowPropEditorToolStripMenuItemClick ( object sender, EventArgs e ) {
            _propEditor.ShowPropertyOf( this, "Plot(" + this.Title + ")" );
        }
        
        
        
        
        private PropEditor _seriesEditor = new PropEditor();
        void ShowSeriesPropsToolStripMenuItemClick ( object sender, EventArgs e ) {
            if ( Series == null ) { return; }
            if ( Series.Count == 1 ) {
                _seriesEditor.ShowPropertyOf( Series[0], "Plot(" + this.Title + ").Series[0]: " + Series[0].Name );
            } else if ( Series.Count > 1 ) {
                SeriesContainer serCon = new SeriesContainer();
                serCon.Series = Series;
                _seriesEditor.ShowPropertyOf( serCon, "Plot(" + this.Title + ").Series" );
            }
        }
        
        public enum PlotCursorBound {
            NONE,
            TO_NEAREST_1D_X,
            TO_NEAREST_1D_Y,
            TO_NEAREST_2D,
        }
        
        public PointF CursorBoundTo( PlotCursorBound bounding, PointF cursorDataSet, Point pointOnPlot ) {
            double scalerConvX = canvas.Width  / ( AxisLimitsX.Max - AxisLimitsX.Min );
            double scalerConvY = canvas.Height / ( AxisLimitsY.Max - AxisLimitsY.Min );
            double distNearest = double.MaxValue;
            PointF cursorDataSetNearest = cursorDataSet;
            
            if ( bounding == PlotCursorBound.NONE ) { return cursorDataSetNearest; }
            else if ( bounding == PlotCursorBound.TO_NEAREST_1D_X ) {
                foreach( Series ser in Series ) {
                    if ( ser.dataX == null ) { continue; }
                    if ( ser.dataY == null ) { continue; }
                    
                    /* Skip datasets with different sizes */
                    if ( ser.dataX.Count != ser.dataY.Count ) { continue; }
                    
                    for ( int idx = 0; idx < ser.dataX.Count; idx++ ) {
                        
                        /* Skip every point that is off the plot now */
                        if ( ser.dataX[idx] < AxisLimitsX.Min ) { continue; }
                        if ( ser.dataX[idx] > AxisLimitsX.Max ) { continue; }
                        
                        if ( ser.dataY[idx] < AxisLimitsY.Min ) { continue; }
                        if ( ser.dataY[idx] > AxisLimitsY.Max ) { continue; }
                        
                        PointF dataPointOnPlot = new PointF();
                        /* Point on a plot */
                        dataPointOnPlot.X = (float)( scalerConvX * ( ser.dataX[idx] - AxisLimitsX.Min ) );
                        double distCurrent = Math.Abs(pointOnPlot.X - dataPointOnPlot.X);
                        if ( distNearest < distCurrent ) { continue; }
                        /* Found new nearest */
                        distNearest = distCurrent;
                        cursorDataSetNearest.X = ser.dataX[idx];
                        cursorDataSetNearest.Y = ser.dataY[idx];
                    }
                }
            } else if ( bounding == PlotCursorBound.TO_NEAREST_1D_Y ) {
                foreach( Series ser in Series ) {
                    if ( ser.dataX == null ) { continue; }
                    if ( ser.dataY == null ) { continue; }
                    
                    /* Skip datasets with different sizes */
                    if ( ser.dataX.Count != ser.dataY.Count ) { continue; }
                    
                    for ( int idx = 0; idx < ser.dataX.Count; idx++ ) {
                        
                        /* Skip every point that is off the plot now */
                        if ( ser.dataX[idx] < AxisLimitsX.Min ) { continue; }
                        if ( ser.dataX[idx] > AxisLimitsX.Max ) { continue; }
                        
                        if ( ser.dataY[idx] < AxisLimitsY.Min ) { continue; }
                        if ( ser.dataY[idx] > AxisLimitsY.Max ) { continue; }
                        
                        PointF dataPointOnPlot = new PointF();
                        /* Point on a plot */
                        dataPointOnPlot.Y = (float)( scalerConvY * ( AxisLimitsY.Max - ser.dataY[idx] ) );
                        double distCurrent = Math.Abs(pointOnPlot.Y - dataPointOnPlot.Y);
                        if ( distNearest < distCurrent ) { continue; }
                        /* Found new nearest */
                        distNearest = distCurrent;
                        cursorDataSetNearest.X = ser.dataX[idx];
                        cursorDataSetNearest.Y = ser.dataY[idx];
                    }
                }                
            } else if ( bounding == PlotCursorBound.TO_NEAREST_2D ) {
                foreach( Series ser in Series ) {
                    if ( ser.dataX == null ) { continue; }
                    if ( ser.dataY == null ) { continue; }
                    
                    /* Skip datasets with different sizes */
                    if ( ser.dataX.Count != ser.dataY.Count ) { continue; }
                    
                    for ( int idx = 0; idx < ser.dataX.Count; idx++ ) {
                        
                        /* Skip every point that is off the plot now */
                        if ( ser.dataX[idx] < AxisLimitsX.Min ) { continue; }
                        if ( ser.dataX[idx] > AxisLimitsX.Max ) { continue; }
                        
                        if ( ser.dataY[idx] < AxisLimitsY.Min ) { continue; }
                        if ( ser.dataY[idx] > AxisLimitsY.Max ) { continue; }
                        
                        PointF dataPointOnPlot = new PointF();
                        /* Point on a plot */
                        dataPointOnPlot.X = (float)( scalerConvX * ( ser.dataX[idx] - AxisLimitsX.Min ) );
                        dataPointOnPlot.Y = (float)( scalerConvY * ( AxisLimitsY.Max - ser.dataY[idx] ) );
                        
                        double dX = pointOnPlot.X - dataPointOnPlot.X;
                        double dY = pointOnPlot.Y - dataPointOnPlot.Y;
                        double distCurrent = Math.Sqrt( ( dX * dX ) + ( dY * dY ) );
                        if ( distNearest < distCurrent ) { continue; }
                        /* Found new nearest */
                        distNearest = distCurrent;
                        cursorDataSetNearest.X = ser.dataX[idx];
                        cursorDataSetNearest.Y = ser.dataY[idx];
                    }
                }
            }
            return cursorDataSetNearest;
        }
        
        public PointF GetCursorData( PlotCursorBound bounding = PlotCursorBound.NONE ) {
            PointF cursorDataSet = new PointF( float.NaN, float.NaN );
            Point pointOnPlot = this.PointToClient( MousePosition );
            pointOnPlot.X -= canvas.Left;
            if ( ( pointOnPlot.X <= 0 ) || ( pointOnPlot.X >= canvas.Width ) ) {
                return cursorDataSet;
            }
            
            pointOnPlot.Y -= canvas.Top;
            if ( ( pointOnPlot.Y <= 0 ) || ( pointOnPlot.Y >= canvas.Height ) ) {
                return cursorDataSet;
            }
            
            cursorDataSet.X = (float)( AxisLimitsX.Min + ( (float)pointOnPlot.X / canvas.Width ) * ( AxisLimitsX.Max - AxisLimitsX.Min ) );
            cursorDataSet.Y = (float)( AxisLimitsY.Min + ( ( 1 - (float)pointOnPlot.Y / canvas.Height ) ) * ( AxisLimitsY.Max - AxisLimitsY.Min ) );
            
            if ( bounding == PlotCursorBound.NONE ) { return cursorDataSet; }
            
            return CursorBoundTo( bounding, cursorDataSet, pointOnPlot );
        }
        
    }
    
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Marker : PlotComponentBase {
        private Color   _color = Color.Blue;
        private char    _symbol = ' ';
        
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Bindable(true)]
        [DefaultValue(typeof(Color), "Color.Blue")]
        [Category("VisBox")]
        public Color Color {
            get { return _color; }
            set { _color = value; requiredRefresh(); }
        }
        
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Bindable(true)]
        [DefaultValue(typeof(char), " ")]
        [Category("VisBox")]
        public char Symbol {
            get { return _symbol; }
            set { _symbol = value; requiredRefresh(); }
        }
        
        private void requiredRefresh() {
            if ( RequiredRefresh != null ) { RequiredRefresh( this ); }
        }
        
        public Marker() {
            
        }
        
        public Marker(Color? color = null, char symbol = ' ') {
            this.Color = color ?? Color.Blue;
            this.Symbol = symbol;
        }
    }
    
    
    public class PlotComponentBase {
        public VisBox.Plot.RequiredRefreshEvent RequiredRefresh;
        public PlotComponentBase() { }
    }
}
