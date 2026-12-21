/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 02.05.2021
 * Time: 11:51
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VisBox {
    
    [DefaultEvent("ValueChanged")]
    /// <summary>
    /// Description of ZipBar.
    /// </summary>
    public partial class ZipBar : VisElement {
        private bool mouseDown = false;
        private int _valueInt = 0;
        private int _parts = 10;
        public int Parts {
            get { return _parts; }
            set { _parts = value; }
        }
        
        private float _increment = 0.05f;
        [DefaultValue(typeof(float), "0.05")]
        [Description("Smallest value that will be added when MouseWheel detected on this Control. Used when property Fix2Nearby is disabled")]
        public float Incrementer {
            get { return _increment; }
            set { _increment = value; }
        }
        
        private bool _fix2Nearby = false;
        [DefaultValue(typeof(bool), "False")]
        public bool Fix2Nearby {
            get { return _fix2Nearby; }
            set { _fix2Nearby = value; }
        }
        
        
        private Color _colorLine = Color.Black;
        [DefaultValue(typeof(Color), "Black")]
        public Color ColorLine {
            get { return _colorLine; }
            set { _colorLine = value; }
        }
        
        private Color _colorHandle = Color.Gainsboro;
        [DefaultValue(typeof(Color), "Gainsboro")]
        public Color ColorHandle {
            get { return _colorHandle; }
            set { _colorHandle = value; }
        }
        
        private int _handleWid = 5, _handleWidOrg = 5;
        private int _handleHei = 8, _handleHeiOrg = 8;
        
        public ZipBar() {
            InitializeComponent();
            this.MouseWheel += ZipBarMouseWheelHandler;
            _borderWidth = 2;
        }
        
        pixelsLimits getPixelsLimitsX(Rectangle rectToDraw) {
            /* From left to right */
            int xBase = rectToDraw.X + _handleWid + 1;
            int xEnd = rectToDraw.X + rectToDraw.Width - ( _handleWid + 2 );
            return new pixelsLimits(xBase, xEnd);
        }
        
        pixelsLimits getPixelsLimitsY(Rectangle rectToDraw) {
            int yBase   = rectToDraw.Y + rectToDraw.Height - ( _handleWid + 2 );
            int yEnd    = rectToDraw.Y + _handleWid + 1;
            return new pixelsLimits(yBase, yEnd);
        }
        
        void ZipBarPaint(object sender, PaintEventArgs e) {
            Pen p1 = new Pen( _colorLine );
            
            Rectangle rectInner = GetInnerRectToDraw();
            Graphics gr = e.Graphics;
            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(ref gr, forceSqare: false);
            
            if ( rectToDraw.Width <= ( 2*_handleWid + 3 ) ) { rectToDraw.Width = 2*_handleWid + 3; }
            if ( rectToDraw.Height <= ( 2*_handleHei + 3 ) ) { rectToDraw.Height = 2*_handleHei + 3; }
            
            if ( rectToDraw.Width <= (3*_handleWid)/2 ) { _handleWid = (3*rectToDraw.Width)/2; }
            else { _handleWid = _handleWidOrg; }
            
            if ( rectToDraw.Height <= (3*_handleHei)/2 ) { _handleHei = (3*rectToDraw.Height)/2; }
            else { _handleHei = _handleHeiOrg; }
            
            if ( _parts <= 1 ) { _parts = 2; }
            
            float x = 0, y = rectToDraw.Y + rectToDraw.Height/2;
            
            if ( LayoutDirection == Direction.Horizontal ) {
                pixelsLimits xLim = getPixelsLimitsX(rectToDraw);
                int pixelsTotal = Math.Abs(xLim.End - xLim.Base);
                y = rectToDraw.Y + rectToDraw.Height/2;
                
                e.Graphics.DrawLine( p1, xLim.Base, y, xLim.End, y );
                
                for ( int i = 0; i < _parts; i++ ) {
                    x = xLim.Base + ( i * pixelsTotal )/( _parts - 1 );
                    e.Graphics.DrawLine( p1, x, y - 4, x, y + 4 );
                }
                
                /* Calculate X coordinate of a handle (handle's center) */
                if ( _fix2Nearby )  { x = ( _valueInt * pixelsTotal ) / ( _parts - 1 ); }
                else                { x = (int)((float)_value * pixelsTotal); }
                x = xLim.Base + x;
                
                DrawHandle( e, new Rectangle( (int)x - _handleWid, (int)y - _handleHei, 2*_handleWid + 1, 2*_handleHei + 1 ) );
            } else {
                pixelsLimits yLim = getPixelsLimitsY(rectToDraw);
                int pixelsTotal = Math.Abs(yLim.End - yLim.Base);
                x = rectToDraw.X + rectToDraw.Width/2;
                
                /* Draw vertical line */
                e.Graphics.DrawLine( p1, x, yLim.Base, x, yLim.End );
                
                for ( int i = 0; i < _parts; i++ ) {
                    y = yLim.Base - ( i * pixelsTotal )/( _parts - 1 );
                    e.Graphics.DrawLine( p1, x - 4, y, x + 4, y );
                }
                
                /* Calculate Y coordinate of a handle (handle's center) */
                if ( _fix2Nearby )  { y = ( _valueInt * pixelsTotal ) / ( _parts - 1 ); }
                else                { y = (int)((float)_value * pixelsTotal); }
                
                y = yLim.Base - y;

                /* Due to the rotation of direction, handle.height must be swapped with handle.width */
                DrawHandle( e, new Rectangle( (int)x - _handleHei, (int)y - _handleWid, 2*_handleHei + 1, 2*_handleWid + 1 ) );
            }
            DrawTextOn(ref gr, rectInner);
        }
        
        
        private void DrawHandle( PaintEventArgs e, Rectangle r1 ) {
            e.Graphics.SmoothingMode = SmoothingMode.None;
            
            e.Graphics.FillRectangle( new SolidBrush( cUpOutter ), r1 );
            
            r1.Width -= 1;
            r1.Height -= 1;
            
            e.Graphics.FillRectangle( new SolidBrush( cDownOutter ), r1 );
            
            r1.X += 1;
            r1.Y += 1;
            r1.Width -= 1;
            r1.Height -= 1;
            
            e.Graphics.FillRectangle( new SolidBrush( cUpInner ), r1 );
            
            r1.Width -= 1;
            r1.Height -= 1;
            
            e.Graphics.FillRectangle( new SolidBrush( cDownInner ), r1 );
            
            r1.X += 1;
            r1.Y += 1;
            r1.Width -= 1;
            r1.Height -= 1;
            
            e.Graphics.FillRectangle( new SolidBrush( _colorHandle ), r1 );
        }
        
        private void ZipBarMouseWheelHandler(object sender, System.Windows.Forms.MouseEventArgs e) {
            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(forceSqare: false);
            int dValue = 0;
            if ( e.Delta > 0 ) { dValue = +1; }
            if ( e.Delta < 0 ) { dValue = -1; }
            
            float val = Value;
            int pixelsTotal = 0;
            
            if ( LayoutDirection == Direction.Horizontal ) {
                /* From left to right */
                pixelsLimits xLim = getPixelsLimitsX(rectToDraw);
                pixelsTotal = Math.Abs(xLim.End - xLim.Base);
            } else {
                /* From bottom to top */
                pixelsLimits yLim = getPixelsLimitsY(rectToDraw);
                pixelsTotal = Math.Abs(yLim.End - yLim.Base);
            }
            
            if ( _fix2Nearby ) {
                _valueInt += dValue;
                if ( _valueInt < 0 ) { _valueInt = 0; }
                if ( _valueInt >= _parts ) { _valueInt = _parts - 1; }
                
                val = (float)_valueInt /( _parts - 1 );
            } else {
                val += dValue*_increment;
            }
            
            if      ( val < 0 ) { val = 0; }
            else if ( val > 1 ) { val = 1; }
            Value = val;
        }
        
        void ZipBarMouseDown(object sender, MouseEventArgs e) { mouseDown = true; }
        
        void ZipBarMouseUp(object sender, MouseEventArgs e) { mouseDown = false; }
        
        void ZipBarMouseMove(object sender, MouseEventArgs e) {
            if ( !mouseDown ) { return; }
            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(forceSqare: false);
            float val = 0;
            int valPixels = 0, pixelsTotal = 0;
            Point pos = PointToClient( Cursor.Position );
            
            if ( LayoutDirection == Direction.Horizontal ) {
                /* From left to right */
                pixelsLimits xLim = getPixelsLimitsX(rectToDraw);
                pixelsTotal = Math.Abs(xLim.End - xLim.Base);
                valPixels = pos.X - xLim.Base;
            } else {
                /* From bottom to top */
                pixelsLimits yLim = getPixelsLimitsY(rectToDraw);
                pixelsTotal = Math.Abs(yLim.End - yLim.Base);
                valPixels = yLim.Base - pos.Y;
            }
            
            if ( _fix2Nearby ) {
                int partSizePx = pixelsTotal / ( _parts - 1 );
                
                _valueInt = ( ( _parts - 1 ) * ( valPixels + partSizePx/2 ) ) / pixelsTotal;
                
                if ( _valueInt < 0 ) { _valueInt = 0; }
                if ( _valueInt >= _parts ) { _valueInt = _parts - 1; }
                
                val = (float)_valueInt /( _parts - 1 );
            } else {
                val = (float)( valPixels ) / pixelsTotal;
            }
            
            if      ( val < 0 ) { val = 0; }
            else if ( val > 1 ) { val = 1; }
            Value = val;
        }
    }
    
    public class pixelsLimits {
        public int Base;
        public int End;
        public pixelsLimits(int Base, int End) {
            this.Base = Base;
            this.End = End;
        }
    }
}
