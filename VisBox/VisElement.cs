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
		
        #region TYPEDEFS
        public enum Shape {
            Rectangle,
            Ellipse
        }
        
        public enum VisFlatStyle {
            Flat,
            Collapsed,
            Popup
        }
        
        public enum Direction {
            Horizontal,
            Vertical
        }
        #endregion
	    
        #region PRIVATE_VARIABLES
        private string _text = "";
        protected bool _resizeDelayEnabled = true;
        private bool _rebuildStaticBitmap = true;
        private Bitmap _bmpBackgroudStaticPart = null;
        
        protected Color cDownOutter = Color.FromArgb(255, 255, 255, 255);
        protected Color cDownInner = Color.FromArgb(255, 227, 227, 227);
		
        protected Color cUpOutter = Color.FromArgb(255, 160, 160, 160);
        protected Color cUpInner = Color.FromArgb(255, 105, 105, 105);
        
        protected PointF CenterOfDrawArea {
            get { return new PointF(
                _rectDrawWithOutText.X + _rectDrawWithOutText.Width/2,
                _rectDrawWithOutText.Y + _rectDrawWithOutText.Height/2 );
            }
        }
        
        private Bitmap _bmpForrectCalc = new Bitmap(1, 1);
        private Rectangle _rectInner = new Rectangle();
        protected Rectangle RectInner {
            get { return _rectInner; }
        }
        
        protected bool _forceRectAreaSquare = false;
        private Rectangle _rectDrawWithOutText = new Rectangle();
        protected Rectangle RectDrawWithOutText {
            get { return _rectDrawWithOutText; }
        }
        #endregion
		
        #region PROPERTIES
        private Timer _timerResize = new Timer();
        protected int ResizeDelay { get { return _timerResize.Interval; } set { _timerResize.Interval = value; } }
        
        protected Padding _paddingInner = new Padding(0, 0, 0, 0);
        public Padding PaddingInner {
            get { return _paddingInner; }
            set {
                _paddingInner = value;
                updateRectInner();
                requestStaticBuild();
            }
        }
        
        [EditorBrowsable(EditorBrowsableState.Always)]
        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Bindable(true)]
        [DefaultValue(typeof(string), "")]
        public override string Text {
            get { return _text; }
            set {
                _text = value;
                updateRectInner();
            }
        }
		
        private VisFlatStyle _flatStyle = VisFlatStyle.Flat;
        [Category("VisBox")]
        [DefaultValue(typeof(VisFlatStyle), "Flat")]
        public VisFlatStyle FlatStyle {
            get { return _flatStyle; }
            set {
                _flatStyle = value;
                updateRectInner();
                Internal_FlatStyleChanged();
                requestStaticBuild();
            }
        }
		
        private Direction _direction = Direction.Horizontal;
        [Category("VisBox")]
        [DefaultValue(typeof(Direction), "Horizontal")]
        public Direction LayoutDirection {
            get { return _direction; }
            set {
                _direction = value;
                updateRectInner();
                requestStaticBuild();
            }
        }
		
        protected float _value = 0;
        [Category("VisBox")]
        [DefaultValue(typeof(float), "0")]
        [Description("Always from 0.0 to 1.0")]
        public float Value {
            get { return _value; }
            set {
                if (value >= 0 && value <= 1.0f) {
                    _value = value;
                } else if (value < 0) {
                    _value = 0.0f;
                } else {
                    _value = 1.0f;
                }
                this.Invalidate();
                OnValueChanged(new EventArgs());
            }
        }
		
        protected bool _state = false;
        [Category("VisBox")]
        [DefaultValue(typeof(bool), "False")]
        public bool State {
            get { return _state; }
            set {
                _state = value;
                stateChanged();
                Invalidate();
                OnStateChanged(new EventArgs());
            }
        }
		
        protected Color _colorOn = Color.Red;
        [Category("VisBox")]
        [DefaultValue(typeof(Color), "Red")]
        public virtual Color ColorOn {
            get { return _colorOn; }
            set {
                _colorOn = value;
                colorChanged();
            }
        }
		
        protected Color _colorOff = Color.Maroon;
        [Category("VisBox")]
        [DefaultValue(typeof(Color), "Maroon")]
        public virtual Color ColorOff {
            get { return _colorOff; }
            set {
                _colorOff = value;
                colorChanged();
            }
        }
		
        protected Color _colorInner = SystemColors.Control;
        [Category("VisBox")]
        [DefaultValue(typeof(Color), "Control")]
        public Color ColorInner {
            get { return _colorInner; }
            set {
                _colorInner = value;
                requestStaticBuild();
            }
        }
		
        protected Color _colorBorder = Color.DarkGray;
        [Category("VisBox")]
        [DefaultValue(typeof(Color), "DarkGray")]
        public Color ColorBorder {
            get { return _colorBorder; }
            set {
                _colorBorder = value;
                requestStaticBuild();
            }
        }
		
        protected float _borderWidth = 0;
        [Category("VisBox")]
        [DefaultValue(typeof(float), "0")]
        public float BorderWidth {
            get { return _borderWidth; }
            set {
                _borderWidth = value;
                requestStaticBuild();
                this.Invalidate();
            }
        }
		
        protected ContentAlignment _textAlignment = ContentAlignment.BottomCenter;
        [Category("VisBox")]
        [DefaultValue(typeof(ContentAlignment), "BottomCenter")]
        [Description("text alignment on a Control")]
        public ContentAlignment TextAlign {
            get { return _textAlignment; }
            set {
                _textAlignment = value;
                updateRectInner();
                requestStaticBuild();
                this.Invalidate();
            }
        }
        #endregion
		
        public VisElement() {
            InitializeComponent();
            this.PaddingChanged += VisElement_PaddingChanged;
            this.DoubleBuffered = true;
            _timerResize.Interval = 500;
            _timerResize.Tick += timerResize_Tick;
        }
        
        #region PUBLIC_METHODS
        public event EventHandler StateChanged;
        public event EventHandler ValueChanged;
        
        /// <summary>
        /// Gets current state of VisElement.
        /// </summary>
        /// <returns></returns>
        public bool GetState() {
            return _state;
        }
		
        /// <summary>
        /// Turn on  the VisElement.
        /// </summary>
        public void On() {
            State = true;
        }
		
        /// <summary>
        /// Turn off the VisElement.
        /// </summary>
        public void Off() {
            State = false;
        }
		
        /// <summary>
        /// Toggle state of VisElement.
        /// </summary>
        public void Toggle() {
            State = !GetState();
        }
		
        public int GetScaledValue(int max) {
            return (int)GetScaledValue((float)0, (float)max);
        }
        public int GetScaledValue(int min, int max) {
            return (int)GetScaledValue((float)min, (float)max);
        }
		
        public float GetScaledValue(float max) {
            return GetScaledValue(0.0f, max);
        }
        public float GetScaledValue(float min, float max) {
            return _value * (max - min) + min;
        }
		
        public Rectangle GetInnerRectToDraw() {
            return this.RectInner;
        }
        
        public static StringFormat TextAlignmentToStringFormat(ContentAlignment alignment) {
            StringFormat strFormat = new StringFormat();
            strFormat.Alignment = StringAlignment.Center;
            strFormat.LineAlignment = StringAlignment.Center;
            
            switch (alignment) {
                case ContentAlignment.TopLeft:
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment = StringAlignment.Near;
                    break;
                case ContentAlignment.TopCenter:
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment = StringAlignment.Center;
                    break;
                case ContentAlignment.TopRight:
                    strFormat.LineAlignment = StringAlignment.Near;
                    strFormat.Alignment = StringAlignment.Far;
                    break;
                case ContentAlignment.MiddleLeft:
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment = StringAlignment.Near;
                    break;
                case ContentAlignment.MiddleCenter:
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment = StringAlignment.Center;
                    break;
                case ContentAlignment.MiddleRight:
                    strFormat.LineAlignment = StringAlignment.Center;
                    strFormat.Alignment = StringAlignment.Far;
                    break;
                case ContentAlignment.BottomLeft:
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment = StringAlignment.Near;
                    break;
                case ContentAlignment.BottomCenter:
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment = StringAlignment.Center;
                    break;
                case ContentAlignment.BottomRight:
                    strFormat.LineAlignment = StringAlignment.Far;
                    strFormat.Alignment = StringAlignment.Far;
                    break;
            }
            return strFormat;
        }
        #endregion
		
        #region PRIVATE_METHODS
        void VisElement_PaddingChanged(object sender, EventArgs e) {
            updateRectInner();
        }
        
        private void VisElementSizeChanged(object sender, EventArgs e) {
            if (_resizeDelayEnabled) {
                _timerResize.Stop();
                _timerResize.Start();
            }
            updateRectInner();
        }
        
        private void timerResize_Tick(object sender, EventArgs e) {
            buildBackgroundBitmap();
            updateRectInner();
            _timerResize.Stop();
            this.Refresh();
        }
		
        private void VisElementPaint(object sender, PaintEventArgs e) {
            if (_bmpBackgroudStaticPart == null) {
                buildBackgroundBitmap();
                _rebuildStaticBitmap = true;
            }
		    
            if (_rebuildStaticBitmap) {
                _rebuildStaticBitmap = false;
                Graphics gr = Graphics.FromImage(_bmpBackgroudStaticPart);
                redrawStaticBackground(ref gr);
            }
            e.Graphics.DrawImage((Image)_bmpBackgroudStaticPart, 0, 0);
		    
            Graphics grPaint = e.Graphics;
            redrawDynamic(ref grPaint);
        }
        
        private void updateRectInner() {
            _rectInner = new Rectangle(
              Padding.Left + _paddingInner.Left,
              Padding.Top + _paddingInner.Top,
              Width - Padding.Left - Padding.Right - _paddingInner.Left - _paddingInner.Right,
              Height - Padding.Bottom - Padding.Top - _paddingInner.Bottom - _paddingInner.Top);
            
            if (FlatStyle != VisFlatStyle.Flat) {
                _rectInner.X += 2;
                _rectInner.Y += 2;
                _rectInner.Width -= 4;
                _rectInner.Height -= 4;
            }
            
            _rectDrawWithOutText = _rectInner;
            StringFormat strFormat = TextAlignmentToStringFormat(this._textAlignment);
            
            if ( Text != null ) {
                if ( Text.Length > 0 ) {
                    Graphics gr = Graphics.FromImage( _bmpForrectCalc );
                    string strTextAfterFormat = string.Format(this.Text, this.Value);
                    SizeF textSize = gr.MeasureString(strTextAfterFormat, Font, new SizeF(_rectInner.Width, _rectInner.Height),
                                         StringFormat.GenericTypographic);
                    if (strFormat.LineAlignment != StringAlignment.Center) {
                        _rectDrawWithOutText.Height -= (int)textSize.Height;
                    }
                    
                    if (strFormat.Alignment != StringAlignment.Center) {
                        _rectDrawWithOutText.Width -= (int)textSize.Width;
                    }
                    
                    if ( _forceRectAreaSquare ) {
                        _rectDrawWithOutText.Width = (_rectDrawWithOutText.Width < _rectDrawWithOutText.Height) ? _rectDrawWithOutText.Width : _rectDrawWithOutText.Height;
                        _rectDrawWithOutText.Height = _rectDrawWithOutText.Width;
                    }
                    
                    switch (strFormat.LineAlignment) {
                        case StringAlignment.Near   : _rectDrawWithOutText.Y =  _rectInner.Height - _rectDrawWithOutText.Height; break;
                        case StringAlignment.Center : _rectDrawWithOutText.Y = (_rectInner.Height - _rectDrawWithOutText.Height) / 2; break;
                        case StringAlignment.Far    : _rectDrawWithOutText.Y = 0; break;
                    }
                    _rectDrawWithOutText.Y += _rectInner.Y;
                    
                    switch (strFormat.Alignment) {
                        case StringAlignment.Near   : _rectDrawWithOutText.X =  _rectInner.Width - _rectDrawWithOutText.Width; break;
                        case StringAlignment.Center : _rectDrawWithOutText.X = (_rectInner.Width - _rectDrawWithOutText.Width) / 2; break;
                        case StringAlignment.Far    : _rectDrawWithOutText.X = 0; break;
                    }
                    _rectDrawWithOutText.X += _rectInner.X;
                }
            }
            requestStaticBuild();
        }
        #endregion
		
        #region PROTECTED_METHODS
        protected virtual void Internal_FlatStyleChanged() {
          
        }
		
        protected virtual void colorChanged() {
            Invalidate();
        }
        
        protected virtual void stateChanged() {
        }
        
        protected virtual void OnValueChanged(EventArgs e) {
            if (ValueChanged == null) {
                return;
            }
            ValueChanged(this, e);
        }
        
        protected virtual void OnStateChanged(EventArgs e) {
            if (StateChanged == null) {
                return;
            }
            StateChanged(this, e);
        }
        
        protected void requestStaticBuild() {
            _rebuildStaticBitmap = true;
        }
        
        
        protected void DrawTextOn(ref Graphics gr) {
            if (Text == null) {
                return;
            }
            if (Text.Length == 0) {
                return;
            }
            
            StringFormat strFormat = TextAlignmentToStringFormat(this._textAlignment);
            string strTextAfterFormat = string.Format(this.Text, this.Value);
            gr.DrawString(strTextAfterFormat, this.Font, new SolidBrush(this.ForeColor), _rectInner, strFormat);
        }
		
        protected void buildBackgroundBitmap() {
            if ((Height == 0) || (Width == 0)) {
                return;
            }
            if (_bmpBackgroudStaticPart != null) {
                _bmpBackgroudStaticPart.Dispose();
            }
            _bmpBackgroudStaticPart = new Bitmap(Width, Height);
            requestStaticBuild();
        }
        
        protected virtual void redrawDynamic(ref Graphics gr) {
        }
		
        protected virtual void redrawStaticBackground(ref Graphics gr) {
            gr.Clear( BackColor );
            if (FlatStyle != VisFlatStyle.Flat) {
                Rectangle r1 = new Rectangle(Padding.Left, Padding.Top,
                                   Width - Padding.Left - Padding.Right, Height - Padding.Bottom - Padding.Top);
                
                Color cUpOutter1 = cUpOutter;
                Color cDownOutter1 = cDownOutter;
                Color cUpInner1 = cUpInner;
                Color cDownInner1 = cDownInner;
                
                if (FlatStyle == VisFlatStyle.Collapsed) {
                    Color c1 = cDownOutter1;
                    cDownOutter1 = cUpOutter1;
                    cUpOutter1 = c1;
                    
                    c1 = cDownInner1;
                    cDownInner1 = cUpInner1;
                    cUpInner1 = c1;        
                }
                
                gr.FillRectangle(new SolidBrush(cUpOutter1), r1);
                r1.Width -= 1;
                r1.Height -= 1;
                gr.FillRectangle(new SolidBrush(cDownOutter1), r1);                
                
                r1.X += 1;
                r1.Y += 1;
                r1.Width -= 1;
                r1.Height -= 1;
                gr.FillRectangle(new SolidBrush(cUpInner1), r1);
                
                r1.Width -= 1;
                r1.Height -= 1;
                gr.FillRectangle(new SolidBrush(cDownInner1), r1);
                
                r1.X += 1;
                r1.Y += 1;
                r1.Width -= 1;
                r1.Height -= 1;
                gr.FillRectangle(new SolidBrush(_colorInner), r1);
            }
        }
        #endregion
    }
}
