/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 02.05.2021
 * Time: 08:14
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VisBox {

	/// <summary>
	/// Description of Lamp.
	/// </summary>
	public partial class Lamp : VisElement {
		
	    protected ContentAlignment _textAlignment = ContentAlignment.BottomCenter;
        [Category("VisBox")]
        [DefaultValue(typeof(ContentAlignment), "BottomCenter")]
        [Description("text alignment on a Control")]
	    public ContentAlignment TextAlign {
	        get { return _textAlignment; }
	        set { _textAlignment = value; this.Invalidate(); }
	    }
	    
		public Lamp() {
			InitializeComponent();
			_borderWidth = 2;
			Button btn1 = new Button();
		}
		
		
		void LampPaint(object sender, PaintEventArgs e) {
			Rectangle rectInner = GetInnerRectToDraw();
//			e.Graphics.FillRectangle( new SolidBrush(Color.Green), rectInner );
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			
			Rectangle rectLamp = rectInner;
            StringFormat strFormat = textAlignmentToStringFormat( this._textAlignment );
			
			SizeF textSize = new SizeF(0, 0);
			if ( Text != null ) {
                textSize = e.Graphics.MeasureString(this.Text, Font, PointF.Empty, StringFormat.GenericTypographic);
                if ( strFormat.LineAlignment != StringAlignment.Center ) {
                    rectLamp.Height -= (int)textSize.Height;
                }
			}
			
			rectLamp.Width = ( rectLamp.Width < rectLamp.Height ) ? rectLamp.Width : rectLamp.Height;
            rectLamp.Height = rectLamp.Width;
            
            switch ( strFormat.LineAlignment ) {
                case StringAlignment.Near   : rectLamp.Y = rectInner.Y + rectInner.Height - rectLamp.Height; break;
                case StringAlignment.Center : rectLamp.Y = rectInner.Y + ( rectInner.Height - rectLamp.Height ) / 2; break;
                case StringAlignment.Far    : rectLamp.Y = rectInner.Y; break;
            }
            
            switch ( strFormat.Alignment ) {
                case StringAlignment.Near   : rectLamp.X = rectInner.X + rectInner.Width - rectLamp.Width; break;
                case StringAlignment.Center : rectLamp.X = rectInner.X + ( rectInner.Width - rectLamp.Width )/ 2; break;
                case StringAlignment.Far    : rectLamp.X = rectInner.X; break;
            }
            
            rectLamp.Width -= 1;
            rectLamp.Height -= 1;
            
            e.Graphics.FillEllipse( new SolidBrush( _colorBorder ), rectLamp );
            rectLamp.Width  -= (int)( 2*_borderWidth );
            rectLamp.Height -= (int)( 2*_borderWidth );
            
            rectLamp.X += (int)( _borderWidth );
            rectLamp.Y += (int)( _borderWidth );
            e.Graphics.FillEllipse( new SolidBrush( _state ? _colorOn : _colorOff ), rectLamp );
            
            if ( Text != null ) {
                SizeF size = e.Graphics.MeasureString(this.Text, Font, PointF.Empty, StringFormat.GenericTypographic);
                /* Draw Text */
                e.Graphics.DrawString( this.Text, this.Font, new SolidBrush( this.ForeColor ), rectInner, strFormat);
			}
		}
        
        private StringFormat textAlignmentToStringFormat(ContentAlignment alignment) {
            StringFormat strFormat = new StringFormat();
            strFormat.Alignment = StringAlignment.Center;
            strFormat.LineAlignment = StringAlignment.Center;
            
            switch ( alignment ) {
                case ContentAlignment.TopLeft       :
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment = StringAlignment.Near;
                    break;
                case ContentAlignment.TopCenter     :
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment = StringAlignment.Center;
                    break;
                case ContentAlignment.TopRight      :
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment = StringAlignment.Far;
                    break;
                case ContentAlignment.MiddleLeft    :
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment = StringAlignment.Near;
                    break;
                case ContentAlignment.MiddleCenter  :
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment = StringAlignment.Center;
                    break;
                case ContentAlignment.MiddleRight   :
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment = StringAlignment.Far;
                    break;
                case ContentAlignment.BottomLeft    :
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment = StringAlignment.Near;
                    break;
                case ContentAlignment.BottomCenter  :
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment = StringAlignment.Center;
                    break;
                case ContentAlignment.BottomRight   :
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment = StringAlignment.Far;
                    break;
            }
            return strFormat;
        }
        
	}
}



