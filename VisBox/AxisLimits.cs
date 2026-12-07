/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 16.05.2026
 * Time: 11:34
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.ComponentModel;

namespace VisBox {
    /// <summary>
    /// Description of AxisLimits.
    /// </summary>
    /// 
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class AxisLimits : PlotComponentBase, IDisposable {
        private double _min = -0.1;
        private double _max = 1.1;
        private bool _autoscale = false;
        private float _automargin = 0.0f;
        
        [Category("VisBox")]
        [Browsable(true)]
        [DefaultValue(typeof(float), "-0,1")]
        public double Min {
            get { return _min; }
            set { _min = value; requiredRefresh(); }
        }
        
        [Category("VisBox")]
        [Browsable(true)]
        [DefaultValue(typeof(float), "1,1")]
        public double Max {
            get { return _max; }
            set { _max = value; requiredRefresh(); }
        }
        
        [Category("VisBox")]
        [Browsable(true)]
        [Description("Overrides user defined axis limits")]
        [DefaultValue(typeof(bool), "False")]
        public bool Autoscale {
            get { return _autoscale; }
            set { _autoscale = value; requiredRefresh(); }
        }
        
        [Category("VisBox")]
        [Browsable(true)]
        [DefaultValue(typeof(float), "0,0")]
        public float AutoscaleMargin {
            get { return _automargin; }
            set { _automargin = value; requiredRefresh(); }
        }
        
        private void requiredRefresh() {
            if ( RequiredRefresh != null ) { RequiredRefresh( this ); }
        }
        
        public AxisLimits() { }
        public AxisLimits(double min, double max, bool autoscale) {
            this.Min = min;
            this.Max = max;
            this.Autoscale = autoscale;
            
        }
        
        #region IDisposable implementation
        public void Dispose() {
            
        }
        #endregion
    }
    
} 