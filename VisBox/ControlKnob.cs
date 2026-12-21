/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 18.05.2021
 * Time: 11:19
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VisBox {
	
	public partial class ControlKnob : VisElement {
		private bool mouseDown = false;
		Color cUpZew1;
		Color cDownZew1;
		Color cUpWew1;
		Color cDownWew1;
		
		private float _offset = 0.05f;
        [DefaultValue(typeof(float), "0.05")]
        [Description("Offset in range <0;1> to draw arrow on a knob")]
        public float Offset {
            get { return _offset; }
            set { _offset = value; }
        }
        
		private float _increment = 0.05f;
		[DefaultValue(typeof(float), "0.05")]
		[Description("Smallest value that will be added when MouseWheel detected on this Control")]
		public float Incrementer {
			get { return _increment; }
			set { _increment = value; }
		}
		
		private Color _colorPointer = Color.Blue;
		[DefaultValue(typeof(Color), "Blue")]
		public Color ColorPointer{
			get { return _colorPointer; }
			set { _colorPointer = value; }
		}
		
		public ControlKnob() {
			InitializeComponent();
			
			this.MouseWheel += MouseWheelHandler;
			
			cUpZew1 = cUpOutter;
			cDownZew1 = cDownOutter;
			cUpWew1 = cUpInner;
			cDownWew1 = cDownInner;
		}
		
		void ControlKnobPaint(object sender, PaintEventArgs e) {
//		    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
//            Rectangle rectInner = GetInnerRectToDraw();
//            Graphics gr = e.Graphics;
//            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(ref gr, forceSqare: true);
//            
//			rectToDraw.Width += -1 + (int)( _borderWidth );
//			rectToDraw.Height += -1 + (int)( _borderWidth );
//			
//			rectToDraw.X -= (int)( _borderWidth / 2 );
//			rectToDraw.Y -= (int)( _borderWidth / 2 );
//			
//			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
//			e.Graphics.DrawEllipse( new Pen( _colorBorder, _borderWidth ), rectToDraw );
//			
//			e.Graphics.FillEllipse( new SolidBrush( cUpZew1 ), rectToDraw );
//			
//			rectToDraw.Width -= 1;
//			rectToDraw.Height -= 1;
//			
//			e.Graphics.FillEllipse( new SolidBrush( cDownZew1 ), rectToDraw );
//			
//			rectToDraw.X += 1;
//			rectToDraw.Y += 1;
//			rectToDraw.Width -= 1;
//			rectToDraw.Height -= 1;
//			
//			e.Graphics.FillEllipse( new SolidBrush( cUpWew1 ), rectToDraw );
//			
//			rectToDraw.Width -= 1;
//			rectToDraw.Height -= 1;
//			
//			e.Graphics.FillEllipse( new SolidBrush( cDownWew1 ), rectToDraw );
//			
//			rectToDraw.X += 1;
//			rectToDraw.Y += 1;
//			rectToDraw.Width -= 1;
//			rectToDraw.Height -= 1;
//			
//			e.Graphics.FillEllipse( new SolidBrush( BackColor ), rectToDraw );
//			
//			PointF relCenter = new PointF( rectToDraw.X + rectToDraw.Width/2, rectToDraw.Y + rectToDraw.Height/2 );
//			PointF Radius = new PointF(0, 0);
//			PointF radius = new PointF(0, 0);
//			
//			float R = rectToDraw.Height/2;
//			float a = (float)rectToDraw.Width/( 2*R );
//			float dr = 0.5f;
//			
//			float angle = ( _value + _offset )*2*(float)Math.PI;
//			
//			Radius.X = a*R*(float)Math.Cos( angle );
//			radius.X = dr*Radius.X;
//			
//			Radius.Y = R*(float)Math.Sin( angle );
//			radius.Y = dr*Radius.Y;
//			
//			Radius.X += relCenter.X;				radius.X += relCenter.X;
//			Radius.Y = relCenter.Y + Radius.Y;		radius.Y = relCenter.Y + radius.Y;
//			
//			e.Graphics.DrawLine( new Pen( _colorPointer ), radius, Radius );
//			
//			DrawTextOn(ref gr, rectInner);
		}
		
		
        protected override void redrawStaticBackground( ref Graphics gr ) {
            base.redrawStaticBackground( ref gr );
            gr.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rectInner = GetInnerRectToDraw();
            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(ref gr, forceSqare: true);
            
            rectToDraw.Width += -1 + (int)( _borderWidth );
            rectToDraw.Height += -1 + (int)( _borderWidth );
            
            rectToDraw.X -= (int)( _borderWidth / 2 );
            rectToDraw.Y -= (int)( _borderWidth / 2 );
            
            gr.DrawEllipse( new Pen( _colorBorder, _borderWidth ), rectToDraw );
            gr.FillEllipse( new SolidBrush( cUpZew1 ), rectToDraw );
            
            rectToDraw.Width -= 1;
            rectToDraw.Height -= 1;
            
            gr.FillEllipse( new SolidBrush( cDownZew1 ), rectToDraw );
            
            rectToDraw.X += 1;
            rectToDraw.Y += 1;
            rectToDraw.Width -= 1;
            rectToDraw.Height -= 1;
            
            gr.FillEllipse( new SolidBrush( cUpWew1 ), rectToDraw );
            
            rectToDraw.Width -= 1;
            rectToDraw.Height -= 1;
            
            gr.FillEllipse( new SolidBrush( cDownWew1 ), rectToDraw );
            
            rectToDraw.X += 1;
            rectToDraw.Y += 1;
            rectToDraw.Width -= 1;
            rectToDraw.Height -= 1;
            
            gr.FillEllipse( new SolidBrush( BackColor ), rectToDraw );
        }
        
        protected override void redrawDynamic( ref Graphics gr ) {
            base.redrawDynamic( ref gr );
            gr.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rectInner = GetInnerRectToDraw();
            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(ref gr, forceSqare: true);
            
            rectToDraw.Width += -5 + (int)( _borderWidth );
            rectToDraw.Height += -5 + (int)( _borderWidth );
            
            rectToDraw.X += 2 - (int)( _borderWidth / 2 );
            rectToDraw.Y += 2 - (int)( _borderWidth / 2 );
            
            PointF relCenter = new PointF( rectToDraw.X + rectToDraw.Width/2, rectToDraw.Y + rectToDraw.Height/2 );
            PointF Radius = new PointF(0, 0);
            PointF radius = new PointF(0, 0);
            
            float R = rectToDraw.Height/2;
            float a = (float)rectToDraw.Width/( 2*R );
            const float dr = 0.5f;
            
            float angle = ( _value + _offset )*2*(float)Math.PI;
            
            Radius.X = a*R*(float)Math.Cos( angle );
            radius.X = dr*Radius.X;
            
            Radius.Y = R*(float)Math.Sin( angle );
            radius.Y = dr*Radius.Y;
            
            Radius.X += relCenter.X;                radius.X += relCenter.X;
            Radius.Y = relCenter.Y + Radius.Y;        radius.Y = relCenter.Y + radius.Y;
            
            gr.DrawLine( new Pen( _colorPointer ), radius, Radius );
            
            DrawTextOn(ref gr, rectInner);
        }
		
		private void MouseWheelHandler(object sender, System.Windows.Forms.MouseEventArgs e) {
			MouseWheeled(e.Delta);
		}
		
        public void MouseWheeled(int delta) {
		    if (delta > 0) { Value += _increment; }
		    if (delta < 0) { Value -= _increment; }
        }
		
		void ZipBarMouseDown(object sender, MouseEventArgs e) { mouseDown = true; }
		
		void ZipBarMouseUp(object sender, MouseEventArgs e) { mouseDown = false; }
		
		void ControlKnobMouseMove(object sender, MouseEventArgs e) {
		    if( !mouseDown ) { return; }
			Rectangle r1 = GetInnerrectToDrawWithOutTextArea(forceSqare: true);
			
			r1.Width -= 4;
			r1.Height -= 4;
			
			r1.X += 2;
			r1.Y += 2;
			
			PointF relCenter = new PointF( r1.X + r1.Width/2, r1.Y + r1.Height/2 );
			PointF relMouse = new PointF( e.X - relCenter.X, e.Y - relCenter.Y );
			float angle = (float)Math.Atan2( relMouse.Y, relMouse.X ) + (float)Math.PI;
			float value = angle/(2*(float)Math.PI) + 0.5f - _offset;
			if ( value > 1 ) { value -= 1; }
			Value = value;
		}
		
	}
}
