/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 16.05.2026
 * Time: 11:44
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;

namespace VisBox {

    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class GridDot : PlotComponentBase, IDisposable {
        private double _value = 0;
        private string _name = "";
        
        [Category("VisBox")]
        public double Value {
            get { return _value; }
            set { _value = value; requiredRefresh(); }
        }
        
        [Category("VisBox")]
        public string Name {
            get { return _name; }
            set { _name = value; requiredRefresh(); }
        }
        
        private void requiredRefresh() {
            if ( RequiredRefresh != null ) { RequiredRefresh( this ); }
        }
        
        public GridDot() {
            this.Name = "0";
            this.Value = 0;
        }
        
        public GridDot(double value, string name = "") {
            this.Name = name;
            this.Value = value;
        }

        #region IDisposable implementation

        public void Dispose() {
            Name = "";
        }

        #endregion
    }
    
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Grid : PlotComponentBase, IDisposable {
        private bool _autoscale = false;
        private bool _gridOn = true;
        private bool _showLables = true;
        private float _scaleFactor = 0.5f;
        protected string _format = "0.###E-0";
        protected Pen _pen = new Pen(Color.Black);
        private Color _lineColor = Color.Red;        
        public Brush LabelBrush = new SolidBrush(Color.DimGray);
        
        [Category("VisBox")]
        [Browsable(true)]
        [Description("Overrides user defined grid settings")]
        [DefaultValue(typeof(bool), "False")]
        public bool Autoscale { get { return _autoscale; } set { _autoscale = value; requiredRefresh(); } }
        
        [Browsable(true)]
        [Category("VisBox")]
        [DefaultValue(typeof(bool), "True")]
        public bool GridOn { get { return _gridOn; } set { _gridOn = value; requiredRefresh(); } }

        [Browsable(true)]
        [Category("VisBox")]
        [DefaultValue(typeof(bool), "True")]
        public bool ShowLables { get { return _showLables; } set { _showLables = value; requiredRefresh(); } }
        
        [Browsable(true)]
        [Category("VisBox")]
        [DefaultValue("0,5")]
        [Description("Used during Autoscale option is set. Describes space bewteen neartest grid lines, in % of total length")]
        public float ScaleFactor { get { return _scaleFactor; } set { _scaleFactor = value; requiredRefresh(); } }
        
        [Browsable(true)]
        [Category("VisBox")]
        [DefaultValue(typeof(Color), "DimGray")]
        public Color LabelColor {
            get { return ((SolidBrush)LabelBrush).Color; }
            set { ((SolidBrush)LabelBrush).Color = value; requiredRefresh(); }
        }
        
        [Browsable(true)]
        [Category("VisBox")]
        [DefaultValue("0.###E-0")]
        [Description("Used during Autoscale option is set. Converts floating point values to given format")]
        public string Format {
            get { return _format; }
            set { _format = value; requiredRefresh(); }
        }
        
        public Pen Pen {
            get { return _pen; }
            set { _pen = value; requiredRefresh(); }
        }
        
        [Browsable(true)]
        [Category("VisBox")]
        [DefaultValue(typeof(Color), "Red")]
        public Color LineColor {
            get { return _pen.Color; }
            set { _pen.Color = value; requiredRefresh(); }
        }
        
        [Browsable(true)]
        [Category("VisBox")]
        [DefaultValue(typeof(float), "1")]
        public float LineWidth {
            get { return _pen.Width; }
            set { _pen.Width = value; requiredRefresh(); }
        }
        
        
        protected List<GridDot> _dots = new List<GridDot>();
        [Category("VisBox")]
        public List<GridDot> Dots {
            get { return _dots; }
            set { _dots = value; requiredRefresh(); }
        }
        
        
        private void requiredRefresh() {
            if ( RequiredRefresh != null ) { RequiredRefresh(this); }
        }
        
        public Grid(bool gridOn = false) {
            this.GridOn = gridOn;
        }
        
        public Grid(List<GridDot> dots, bool gridOn = false) {
            this.GridOn = gridOn;
            this.Dots = dots;
        }
        
        /// <summary>
        /// Create Grid object for given limits
        /// </summary>
        /// <param name="gridMin"></param>
        /// <param name="gridMax"></param>
        /// <param name="usersFormat"></param>
        /// <param name="gridOn"></param>
        public Grid(float gridMin, float gridMax, string usersFormat = "", bool gridOn = false) {
            this.GridOn = gridOn;
            this.Format = usersFormat;
            ReCalculateGrid( gridMin, gridMax );
        }

        #region IDisposable implementation
        public void Dispose() {
            LabelBrush = null;
            _pen = null;
            _format = null;
            if ( _dots != null ) {
                foreach( GridDot dot in _dots ) {
                    if ( dot != null ) {
                        dot.Dispose();
                    }
                }
                _dots.Clear();
                _dots = null;
            }
        }
        #endregion        
        
        /// <summary>
        /// Recalculate grid dots for given conditions
        /// </summary>
        /// <param name="gridMin"></param>
        /// <param name="gridMax"></param>
        public void ReCalculateGrid ( double gridMin, double gridMax, float userScale = 1.0f ) {
            if ( userScale == 0 ) { userScale = 1.0f; }
            if ( Dots != null ) { Dots.Clear(); }
            
            if ( gridMin > gridMax ) {
                double swapMem = gridMin;
                gridMin = gridMax;
                gridMax = swapMem;
            }
            
            Dots = GetGridFromLimits( gridMin, gridMax, this.Format, userScale );
        }
        
        
        /// <summary>
        /// Calculate grid for given limits without creating new instance of an Grid objct
        /// </summary>
        /// <param name="axisMin"></param>
        /// <param name="axisMax"></param>
        /// <param name="usersFormat"></param>
        /// <returns></returns>
        public static List<GridDot> GetGridFromLimits ( double axisMin, double axisMax, string usersFormat = "", float userScale = 1.0f ) {
            List<GridDot> gridDots = new List<GridDot>();
            string gridDotNameFormat = "";
            double gridWidth = 1;
            double gridScale = 1;
            int gridNum = 0;
            
            if ( axisMin == axisMax ) {
                axisMin -= 0.1f;
                axisMax += 0.1f;
            }
            
            double deltaAxis = axisMax - axisMin;
            
            if ( usersFormat.Length == 0 ) {
                gridDotNameFormat = deltaAxis > 99999.0f || deltaAxis < 0.001 ? "0.###E-0" : "";
            } else {
                gridDotNameFormat = usersFormat;
            }
            
            gridWidth = deltaAxis;
            gridScale = 1;
            
            // Calculate grid scale
            while ( gridWidth < 1 ) {
                gridWidth *= 10.0f;
                gridScale *= 0.1f;
            }
            while ( gridWidth > 1 ) {
                gridWidth *= 0.1f;
                gridScale *= 10.0f;
            }
            gridScale *= 0.1f;
            
            gridNum = (int)( deltaAxis / gridScale );
            
            if      ( gridNum > 11 ) { gridScale *= 5; }
            else if ( gridNum >  6 ) { gridScale *= 2; }
            else if ( gridNum <  2 ) { gridScale *= 0.2f; }
            else if ( gridNum <  4 ) { gridScale *= 0.5f; }
            
            gridScale *= userScale;
            gridNum = (int)( deltaAxis / gridScale );
            
            // Calculatee next grid points
            double dGridDot = (int)( axisMin / gridScale ) * gridScale;
            int gridNo = 0;
            int gridNoMax = Math.Max( Math.Min( gridNum, 100 ), 0 ) + 1;
            while ( ( dGridDot <= axisMax ) && ( (gridNo++) <= gridNoMax ) ) {
                gridDots.Add( new GridDot(dGridDot, dGridDot.ToString( gridDotNameFormat )) );
                dGridDot += gridScale;
            }
            
            return gridDots;
        }
    }
}
