/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 16.05.2026
 * Time: 13:57
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.ComponentModel;

namespace VisBox
{
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class AxisMargin : PlotComponentBase {
        private int _left = 0;
        private int _right = 0;
        private int _top = 0;
        private int _bottom = 0;
        
        [Category("VisBox")]
        [Browsable(true)]
        [DefaultValue("0")]
        public int Left {
            get { return _left; }
            set { _left = value; requiredRefresh(); }
        }
        
        [Category("VisBox")]
        [Browsable(true)]
        [DefaultValue("0")]
        public int Right {
            get { return _right; }
            set { _right = value; requiredRefresh(); }
        }
        
        [Category("VisBox")]
        [Browsable(true)]
        [DefaultValue("0")]
        public int Top {
            get { return _top; }
            set { _top = value; requiredRefresh(); }
        }
        
        [Category("VisBox")]
        [Browsable(true)]
        [DefaultValue("0")]
        public int Bottom {
            get { return _bottom;}
            set { _bottom = value; requiredRefresh(); }
        }
        
        private void requiredRefresh() {
            if ( RequiredRefresh != null ) { RequiredRefresh( this ); }
        }
        
        public AxisMargin() { }
        public AxisMargin(int left, int right, int top, int bottom) {
            this.Left = left;
            this.Right = right;
            this.Top = top;
            this.Bottom = bottom;
            
        }
    }
}
