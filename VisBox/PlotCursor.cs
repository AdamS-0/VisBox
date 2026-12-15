/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 30.11.2026
 * Time: 19:43
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Internal;

namespace VisBox {
    /// <summary>
    /// Description of PlotCursor.
    /// </summary>
    public class PlotCursor {
        
        public enum PlotCursorDirection {
            Vertical,
            Horizontal,
        }
        
        private PlotCursorDirection _direction = PlotCursorDirection.Vertical;
        private bool _show = true;
        protected Pen _pen = new Pen(Color.Red);
        private object _tag = null;
        
        [DefaultValue(typeof(PlotCursorDirection), "Vertical")]
        public PlotCursorDirection Direction {
            get { return _direction; }
            set { _direction = value; requiredRefresh(); }
        }
        
        public double Value { get; set; }
        
        [DefaultValue(typeof(bool), "True")]
        public bool Show {
            get { return _show; }
            set { _show = value; requiredRefresh(); }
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
        
        [Category("VisBox"), Bindable(true), DefaultValue(null), Localizable(false), TypeConverter(typeof(StringConverter))]
        public object Tag {
            get { return _tag; }
            set { _tag = value; requiredRefresh(); }
        }
        
        public VisBox.Plot.RequiredRefreshEvent RequiredRefresh;
        private void requiredRefresh() {
            if ( RequiredRefresh != null ) { RequiredRefresh( this ); }
        }
        
        public PlotCursor( float value = 0, PlotCursorDirection direction = PlotCursorDirection.Horizontal ) {
            this.Value = value;
            this.Direction = direction;
        }
        
        public void DrawCursor( ref Graphics gr, Rectangle canvas, AxisLimits axLimsX, AxisLimits axLimsY ) {
            if ( !_show || double.IsNaN( Value ) ) { return; }
            double deltaAxis = 0;
            
            switch ( this._direction ) {
                case PlotCursorDirection.Vertical:
                    deltaAxis = axLimsX.Max - axLimsX.Min;
                    if ( deltaAxis == 0 ) { deltaAxis = 1; }
                    
                    float drawPxX = (float)( (Value - axLimsX.Min)/deltaAxis * ( canvas.Width ) );
                    gr.DrawLine( Pen, drawPxX, 0, drawPxX, 0 + canvas.Height );
                    break;
                    
                case PlotCursorDirection.Horizontal:
                    deltaAxis = axLimsY.Max - axLimsY.Min;
                    if ( deltaAxis == 0 ) { deltaAxis = 1; }
                    
                    float drawPxY = (float)( ( 1 - (Value - axLimsY.Min)/deltaAxis ) * ( canvas.Height ) );
                    gr.DrawLine( Pen, 0, drawPxY, canvas.Width, drawPxY );
                    break;
                    
            }
        }
    }
}
