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
	    
		public Lamp() {
			InitializeComponent();
			_borderWidth = 2;
			Button btn1 = new Button();
		}
		
	    protected override void redrawStaticBackground( ref Graphics gr ) {
	        base.redrawStaticBackground( ref gr );
            gr.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rectInner = GetInnerRectToDraw();
            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(ref gr, forceSqare: true);
            
            rectToDraw.Width -= 1;
            rectToDraw.Height -= 1;
            
            gr.FillEllipse( new SolidBrush( _colorBorder ), rectToDraw );
	    }
	    
	    protected override void redrawDynamic( ref Graphics gr ) {
	        base.redrawDynamic( ref gr );
	        Rectangle rectInner = GetInnerRectToDraw();
            Rectangle rectToDraw = GetInnerrectToDrawWithOutTextArea(ref gr, forceSqare: true);
            
            rectToDraw.Width -= 1;
            rectToDraw.Height -= 1;
            
            rectToDraw.Width  -= (int)( 2*_borderWidth );
            rectToDraw.Height -= (int)( 2*_borderWidth );
            
            rectToDraw.X += (int)( _borderWidth );
            rectToDraw.Y += (int)( _borderWidth );
            gr.SmoothingMode = SmoothingMode.AntiAlias;
            gr.FillEllipse( new SolidBrush( _state ? _colorOn : _colorOff ), rectToDraw );
            DrawTextOn(ref gr, rectInner);
        }
        
	}
}



