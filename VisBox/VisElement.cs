/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 02.05.2021
 * Time: 11:38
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
	/// Description of VisElement.
	/// </summary>
	public partial class VisElement : UserControl {
		
	    private Timer _timerResize = new Timer();
        protected int ResizeDelay {
            get { return _timerResize.Interval; }
            set { _timerResize.Interval = value; }
        }
        
        protected bool _resizeDelayEnabled = true;
        private bool _rebuildStaticBitmap = true;
        private Bitmap _bmpBackgroudStaticPart = null;
        protected void requestStaticBuild() {
            _rebuildStaticBitmap = true;
        }
        
		public enum Shape {
			Rectangle, Ellipse
		}
		
		public event EventHandler ValueChanged;
		protected virtual void OnValueChanged( EventArgs e ){
			if( ValueChanged == null ) { return; }
			ValueChanged( this, e );
		}
		
		public event EventHandler StateChanged;
		protected virtual void OnStateChanged( EventArgs e ){
		    if( StateChanged == null ) { return; }
		    StateChanged( this, e );
		}
		
		protected Padding _paddingInner = new Padding( 0, 0, 0, 0 );
		public Padding PaddingInner {
		    get { return _paddingInner; }
		    set { _paddingInner = value; requestStaticBuild(); }
		}
		    
		protected Color cDownOutter = Color.FromArgb( 255, 255, 255, 255 );
		protected Color cDownInner = Color.FromArgb( 255, 227, 227, 227 );
		
		protected Color cUpOutter = Color.FromArgb( 255, 160, 160, 160 );
		protected Color cUpInner = Color.FromArgb( 255, 105, 105, 105 );
		
		[EditorBrowsable(EditorBrowsableState.Always)]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Bindable(true)]
		[DefaultValue(typeof(string), "")]
		public override string Text { get; set; }
		
		public enum VisFlatStyle{
			Flat,
			Collapsed,
			Popup
		}
		
		private VisFlatStyle _flatStyle = VisFlatStyle.Flat;
		[Category("VisBox")]
		[DefaultValue(typeof(VisFlatStyle), "Flat")]
		public VisFlatStyle FlatStyle{
			get { return _flatStyle; }
			set {
			    _flatStyle = value;
			    Internal_FlatStyleChanged();
			    requestStaticBuild();
			}
		}
		
		protected virtual void Internal_FlatStyleChanged() {
		  
		}
		
		public enum Direction{
			Horizontal,
			Vertical
		}
		
		private Direction _direction = Direction.Horizontal;
		[Category("VisBox")]
		[DefaultValue(typeof(Direction), "Horizontal")]
		public Direction LayoutDirection{
			get { return _direction; }
			set { _direction = value; requestStaticBuild(); }
		}
		
		protected float _value = 0;
		[Category("VisBox")]
        [DefaultValue(typeof(float), "0")]
		[Description("Always from 0.0 to 1.0")]
		public float Value {
			get { return _value; }
			set {
			    if      ( value >= 0 && value <= 1.0f ) { _value = value; }
				else if ( value < 0 )                   { _value = 0.0f; }
				else                                    { _value = 1.0f; }
				this.Invalidate();
				OnValueChanged( new EventArgs() );
			}
		}
		
		protected bool _state = false;
		[Category("VisBox")]
        [DefaultValue(typeof(bool), "False")]
		public bool State {
			get { return _state; }
			set { _state = value; stateChanged(); Invalidate(); OnStateChanged( new EventArgs() );}
		}
		
		protected virtual void stateChanged() { }
		
		protected Color _colorOn = Color.Red;
		[Category("VisBox")]
        [DefaultValue(typeof(Color), "Red")]
		public virtual Color ColorOn {
			get { return _colorOn; }
			set { _colorOn = value; colorChanged(); }
		}
		
		protected Color _colorOff = Color.Maroon;
		[Category("VisBox")]
        [DefaultValue(typeof(Color), "Maroon")]
		public virtual Color ColorOff {
			get { return _colorOff; }
			set { _colorOff = value; colorChanged(); }
		}
		
		protected virtual void colorChanged() {
			Invalidate();
		}
		
		protected Color _colorInner = SystemColors.Control;
		[Category("VisBox")]
        [DefaultValue(typeof(Color), "Control")]
		public Color ColorInner {
			get { return _colorInner; }
			set { _colorInner = value; requestStaticBuild(); }
		}
		
		protected Color _colorBorder = Color.DarkGray;
		[Category("VisBox")]
        [DefaultValue(typeof(Color), "DarkGray")]
		public Color ColorBorder {
			get { return _colorBorder; }
			set { _colorBorder = value; requestStaticBuild(); }
		}
		
		protected float _borderWidth = 0;
		[Category("VisBox")]
        [DefaultValue(typeof(float), "0")]
		public float BorderWidth{
			get { return _borderWidth; }
			set { _borderWidth = value; requestStaticBuild(); this.Invalidate(); }
		}
		
        protected ContentAlignment _textAlignment = ContentAlignment.BottomCenter;
        [Category("VisBox")]
        [DefaultValue(typeof(ContentAlignment), "BottomCenter")]
        [Description("text alignment on a Control")]
        public ContentAlignment TextAlign {
            get { return _textAlignment; }
            set { _textAlignment = value; requestStaticBuild(); this.Invalidate(); }
        }
		
		
		/// <summary>
		/// Gets current state of VisElement.
		/// </summary>
		/// <returns></returns>
		public bool GetState() { return _state; }
		
		
		/// <summary>
		/// Turn on  the VisElement.
		/// </summary>
		public void On() { State = true; }
		
		
		/// <summary>
		/// Turn off the VisElement.
		/// </summary>
		public void Off() { State = false; }
		
		
		/// <summary>
		/// Toggle state of VisElement.
		/// </summary>
		public void Toggle() { State = !GetState(); }
		
		public Rectangle GetInnerRectToDraw() {
			Rectangle rectToDraw = new Rectangle(
				Padding.Left + _paddingInner.Left,
				Padding.Top + _paddingInner.Top,
				Width - Padding.Left - Padding.Right - _paddingInner.Left - _paddingInner.Right,
				Height - Padding.Bottom - Padding.Top - _paddingInner.Bottom - _paddingInner.Top );
			
            if ( FlatStyle != VisFlatStyle.Flat ) {
                rectToDraw.X += 2;
                rectToDraw.Y += 2;
                rectToDraw.Width -= 4;
                rectToDraw.Height -= 4;
            }
            
			return rectToDraw;
		}
		
		public Rectangle GetInnerrectToDrawWithOutTextArea(bool forceSqare = false) {
		    Graphics gr = Graphics.FromImage( new Bitmap(1, 1) );
		    return GetInnerrectToDrawWithOutTextArea( ref gr, forceSqare );
		}
		
		public Rectangle GetInnerrectToDrawWithOutTextArea(ref Graphics gr, bool forceSqare = false) {
            Rectangle rectInner = GetInnerRectToDraw();
            Rectangle rect2Draw = rectInner;
            StringFormat strFormat = TextAlignmentToStringFormat( this._textAlignment );
            
            if ( Text == null ) { return rect2Draw; }
            if ( Text.Length == 0 ) { return rect2Draw; }
            
            SizeF textSize = gr.MeasureString(this.Text, Font, new SizeF( rectInner.Width, rectInner.Height ),
                                              StringFormat.GenericTypographic);
            if ( strFormat.LineAlignment != StringAlignment.Center ) {
                rect2Draw.Height -= (int)textSize.Height;
            }
            
            if ( strFormat.Alignment != StringAlignment.Center ) {
                rect2Draw.Width -= (int)textSize.Width;
            }
            
            if ( forceSqare ) {
                rect2Draw.Width = ( rect2Draw.Width < rect2Draw.Height ) ? rect2Draw.Width : rect2Draw.Height;
                rect2Draw.Height = rect2Draw.Width;
            }
            
            switch ( strFormat.LineAlignment ) {
                case StringAlignment.Near   : rect2Draw.Y = rectInner.Height - rect2Draw.Height; break;
                case StringAlignment.Center : rect2Draw.Y = ( rectInner.Height - rect2Draw.Height ) / 2; break;
                case StringAlignment.Far    : rect2Draw.Y = 0; break;
            }
            rect2Draw.Y += rectInner.Y;
            
            switch ( strFormat.Alignment ) {
                case StringAlignment.Near   : rect2Draw.X = rectInner.Width - rect2Draw.Width; break;
                case StringAlignment.Center : rect2Draw.X = ( rectInner.Width - rect2Draw.Width )/ 2; break;
                case StringAlignment.Far    : rect2Draw.X = 0; break;
            }
            rect2Draw.X += rectInner.X;
            
            return rect2Draw;
		}
		
		public int GetScaledValue( int max ) { return (int)GetScaledValue( (float)0, (float)max ); }
		public int GetScaledValue( int min, int max ) {
			return (int)GetScaledValue( (float)min, (float)max );
		}
		
		public float GetScaledValue( float max ) { return GetScaledValue( 0.0f, max ); }
		public float GetScaledValue( float min, float max ) {
			return _value*( max - min ) + min;
		}
		
		public VisElement() {
			InitializeComponent();
			this.DoubleBuffered = true;
			_timerResize.Interval = 500;
			_timerResize.Tick += timerResize_Tick;
		}
        
		void VisElementSizeChanged ( object sender, EventArgs e ) {
		    if ( _resizeDelayEnabled ) {
		        _timerResize.Stop();
		        _timerResize.Start();
		    }
        }
		
		private void timerResize_Tick(object sender, EventArgs e) {
		    buildBackgroundBitmap();
		    _timerResize.Stop();
		    this.Refresh();
		}
		
		protected void buildBackgroundBitmap() {
		    if ( ( Height == 0 ) || ( Width == 0 ) ) { return; }
		    if ( _bmpBackgroudStaticPart != null ) { _bmpBackgroudStaticPart.Dispose(); }
            _bmpBackgroudStaticPart = new Bitmap( Width, Height );
            requestStaticBuild();
		}
		
		void VisElementPaint(object sender, PaintEventArgs e) {
		    if ( _bmpBackgroudStaticPart == null ) {
		        buildBackgroundBitmap();
		        _rebuildStaticBitmap = true;
		    }
		    
		    if ( _rebuildStaticBitmap ) {
		        _rebuildStaticBitmap = false;
    		    Graphics gr = Graphics.FromImage( _bmpBackgroudStaticPart );
    		    redrawStaticBackground( ref gr );
		    }
	        e.Graphics.DrawImage( (Image)_bmpBackgroudStaticPart, 0, 0 );
		    
		    Graphics grPaint = e.Graphics;
		    redrawDynamic( ref grPaint );
		}
		
		protected virtual void redrawStaticBackground( ref Graphics gr ) {
            if ( FlatStyle != VisFlatStyle.Flat ) {
                Rectangle r1 = new Rectangle( Padding.Left, Padding.Top,
                    Width - Padding.Left - Padding.Right, Height - Padding.Bottom - Padding.Top );
                
                Color cUpOutter1 = cUpOutter;
                Color cDownOutter1 = cDownOutter;
                Color cUpInner1 = cUpInner;
                Color cDownInner1 = cDownInner;
                
                if ( FlatStyle == VisFlatStyle.Collapsed ) {
                    Color c1 = cDownOutter1;
                    cDownOutter1 = cUpOutter1;
                    cUpOutter1 = c1;
                    
                    c1 = cDownInner1;
                    cDownInner1 = cUpInner1;
                    cUpInner1 = c1;        
                }
                
                gr.FillRectangle( new SolidBrush( cUpOutter1 ), r1 );
                r1.Width -= 1; r1.Height -= 1;
                gr.FillRectangle( new SolidBrush( cDownOutter1 ), r1 );                
                
                r1.X += 1; r1.Y += 1;
                r1.Width -= 1; r1.Height -= 1;
                gr.FillRectangle( new SolidBrush( cUpInner1 ), r1 );
                
                r1.Width -= 1; r1.Height -= 1;
                gr.FillRectangle( new SolidBrush( cDownInner1 ), r1 );
                
                r1.X += 1; r1.Y += 1;
                r1.Width -= 1; r1.Height -= 1;
                gr.FillRectangle( new SolidBrush( _colorInner ), r1 );
            }
		}
		
		protected virtual void redrawDynamic( ref Graphics gr ) { }
		
		protected void DrawTextOn(ref Graphics gr) {
		    DrawTextOn( ref gr, GetInnerRectToDraw() );
		}
		
		protected void DrawTextOn(ref Graphics gr, Rectangle rectInner) {
		    if ( Text == null ) { return; }
		    if ( Text.Length == 0 ) { return; }
            
		    StringFormat strFormat = TextAlignmentToStringFormat( this._textAlignment );
            gr.DrawString( this.Text, this.Font, new SolidBrush( this.ForeColor ), rectInner, strFormat);
		}
		
        public StringFormat TextAlignmentToStringFormat(ContentAlignment alignment) {
            StringFormat strFormat = new StringFormat();
            strFormat.Alignment = StringAlignment.Center;
            strFormat.LineAlignment = StringAlignment.Center;
            
            switch ( alignment ) {
                case ContentAlignment.TopLeft       :
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment     = StringAlignment.Near;
                    break;
                case ContentAlignment.TopCenter     :
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment     = StringAlignment.Center;
                    break;
                case ContentAlignment.TopRight      :
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment     = StringAlignment.Far;
                    break;
                case ContentAlignment.MiddleLeft    :
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment     = StringAlignment.Near;
                    break;
                case ContentAlignment.MiddleCenter  :
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment     = StringAlignment.Center;
                    break;
                case ContentAlignment.MiddleRight   :
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment     = StringAlignment.Far;
                    break;
                case ContentAlignment.BottomLeft    :
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment     = StringAlignment.Near;
                    break;
                case ContentAlignment.BottomCenter  :
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment     = StringAlignment.Center;
                    break;
                case ContentAlignment.BottomRight   :
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment     = StringAlignment.Far;
                    break;
            }
            return strFormat;
        }
	}
}
