/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 10.05.2021
 * Time: 08:52
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VisBox
{
	/// <summary>
	/// Description of LCDDisplay.
	/// </summary>
	public partial class LCDDisplay : VisElement
	{
		
		protected Color _blockColorOn = Color.FromArgb(30, 63, 48);
		[DefaultValue(typeof(Color), "30; 63; 48")]
		public Color BlockColorOn {
			get { return _blockColorOn; }
			set { _blockColorOn = value; }
		}
		
		protected Color _blockColorOff = Color.FromArgb(125, 159, 47);
		[DefaultValue(typeof(Color), "125; 159; 47")]
		public Color BlockColorOff {
			get { return _blockColorOff; }
			set { _blockColorOff = value; }
		}
		
		
		protected Color _background = Color.FromArgb(135, 173, 52);
		[DefaultValue(typeof(Color), "135; 173; 52")]
		public Color Background {
			get { return _background; }
			set { _background = value; }
		}
		
		
		protected int _cols = 8;
		public int Cols { get { return _cols; } set { _cols = value; updateArray(); } }
		
		protected int _rows = 1;
		public int Rows { get { return _rows; } set { _rows = value; updateArray(); } }
		
		void LCDDisplayResize(object sender, EventArgs e) {
			bckGrndBmp = new Bitmap( Width, Height );
			
			Graphics gr = Graphics.FromImage( bckGrndBmp );
			gr.Clear( _background );
			gr.Dispose();
			
			clearOnResize();
//			Invalidate();
		}
		
		
		private string _text = "";
		
		[EditorBrowsable(EditorBrowsableState.Always)]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Bindable(true)]
		[DefaultValue(typeof(string), "")]
		public override string Text {
			get { return _text; }
			set { _text = value; Clear(); Print( _text ); }
		}
		
		
		
		char _emptyChar = (char)255;
		
		
		Bitmap bckGrndBmp;
		
		List<string> _array = new List<string>();
		List<string> _arrayLast = new List<string>();
		
		byte px = 0, py = 0;
		
		
		public void SetCursor( byte x, byte y ) { px = x; y = py; }
		
		
		public void Clear() {
			updateArray();
			
			for( int i = 0; i <_rows; i++ ) {
				char[] str = _array[i].ToCharArray();
				for( int j = 0; j < _cols; j++ ) str[j] = ' ';
				_array[i] = new string( str );
			}
			px = 0; py = 0;
		}
		
		
		private void clearOnResize() {
			if( _arrayLast.Count < _rows ) {
				while( _arrayLast.Count < _rows ) _arrayLast.Add( new string( _emptyChar, _cols ) );
			}
			
			for( int j = 0; j < _rows; j++ ) {
				_arrayLast[j] = new string( (char)255, _cols );
				if( _array[j].Length < _cols )
					_array[j] += new string( ' ', _cols - _array[j].Length );
			}
		}
		
		
		
		
		public void Print( string strIn ) {
			updateArray();
		
			string[] lines = strIn.Split( '\n' );
			
			for( int j = 0; j < lines.Length; j++ ) {
				string line = lines[j];
				char[] str = _array[py].ToCharArray();
				
				for( int lid = 0; px < str.Length && px < _cols && lid < line.Length; px++, lid++ )
					str[px] = line[lid];
				
				_array[j] = new string( str );
				
				if( j + 1 < lines.Length ) { py++; px = 0; }// if there is another line
			}
			
			Invalidate();
		}
		
		
		
		
		
		void updateArray() {
			if( _array.Count < _rows ) {
				while( _array.Count < _rows ) _array.Add( new string( ' ', _cols ) );
				while( _arrayLast.Count < _rows ) _arrayLast.Add( new string( _emptyChar, _cols ) );
			}
			
			for( int j = 0; j < _rows; j++ ) {
				if( _array[j].Length < _cols ) _array[j] += new string( ' ', _cols - _array[j].Length );
				if( _arrayLast[j].Length < _cols )
					_arrayLast[j] += new string( _emptyChar, _cols - _arrayLast[j].Length );
			}
		}
		
		
		protected int GetChar(string str, int x, int y) {
			byte ret = 32;
			int id = y * _cols + x;
			
			if (id < str.Length) ret = (byte)str[id];
			
			return ret;
		}
		
		
		public LCDDisplay() {
			InitializeComponent();
			bckGrndBmp = new Bitmap( Width, Height );
			
			Graphics gr = Graphics.FromImage( bckGrndBmp );
			gr.Clear( _background );
			gr.Dispose();
			
			updateArray();
		}
		
		
		private void LCD_TextChanged(object sender, EventArgs e) {
			this.Refresh();
		}
		
		
		void LCDDisplayPaint(object sender, PaintEventArgs e) {
			
			Rectangle r1 = GetInnerRectToDraw();
			PointF relCent = new PointF(10, 10); //r1.X + r1.Width/2, r1.Y + r1.Height/2 
			
			float dx = 6*LCD5x8Char.blockSize + 5*LCD5x8Char.space;
			float dy = 9*LCD5x8Char.blockSize + 8*LCD5x8Char.space;
			
			
			Graphics gr = Graphics.FromImage( bckGrndBmp );
			
//			gr.Clear( _background );
			
			// fill array with missing rows
			if( _array.Count < _rows ) {
				while( _array.Count < _rows ) _array.Add( new string( ' ', _cols ) );
				while( _arrayLast.Count < _rows ) _arrayLast.Add( new string( _emptyChar, _cols ) );
			}
			
			for( int j = 0; j < _rows; j++ ) {
				
				// fill rows with missing spaces
				if( _array[j].Length < _cols ) _array[j] += new string( ' ', _cols - _array[j].Length );
				if( _arrayLast[j].Length < _cols )
					_arrayLast[j] += new string( _emptyChar, _cols - _arrayLast[j].Length );
				
				
				// if j-th row without changes, just skip it
				if( _array[j] == _arrayLast[j] ) continue;
				
				
				for( int i = 0; i < _cols; i++ ) {
					
					if( i < _arrayLast[j].Length ) {
						if( _array[j][i] == _arrayLast[j][i] ) continue;
					}
					
					// here were detected some changes, so we have to update (repaint) this char
					byte[] curByte =  new byte[5];
					int charId = _array[j][i];
					try {
    					if ( charId >= 32 ) {
    						charId -= 32;
    						for( int k = 0; k < 5; k++ ) curByte[k] = _chars[ charId, k ];
    					} else if ( charId < 8 ) {
    						for( int k = 0; k < 5; k++ ) curByte[k] = _customChars[ charId, k ];
    					}
					} catch {
					    for( int k = 0; k < 5; k++ ) curByte[k] = _chars[ 0, k ];
					}
					
					LCD5x8Char.Draw(gr, curByte,
						new PointF( relCent.X + dx*i, relCent.Y + dy*j ), _blockColorOn, _blockColorOff);
					
				}
				
				_arrayLast[j] = _array[j];
			}
			
			gr.Dispose();
			
			BackgroundImage = bckGrndBmp;
			
			
			//	
			if( bckGrndBmp != null && FlatStyle != VisFlatStyle.Flat ) {
				Bitmap myBitmap = (Bitmap)bckGrndBmp;
				
				Rectangle r2 = new Rectangle( Padding.Left, Padding.Top,
					Width - Padding.Left - Padding.Right + 1, Height - Padding.Bottom - Padding.Top + 1 );
				
				r2.Width -= 5;
				r2.Height -= 5;
				r2.X += 2;
				r2.Y += 2;
				
				Bitmap cloneBitmap = myBitmap.Clone( r2, myBitmap.PixelFormat );
				
				// Draw the cloned portion of the Bitmap object.
				e.Graphics.DrawImage( cloneBitmap, r2.X, r2.Y );
			} else {
				e.Graphics.DrawImage( bckGrndBmp, 0, 0 );
			}
			
			
			
			/*
			Rectangle r1 = GetInnerSpace();
			
			PointF relCent = new PointF(10, 10); //r1.X + r1.Width/2, r1.Y + r1.Height/2 
			
			e.Graphics.FillRectangle(new SolidBrush(_background), r1); //_background
			
			float dx = 6*LCD5x8Char.blockSize + 5*LCD5x8Char.space;
			float dy = 9*LCD5x8Char.blockSize + 8*LCD5x8Char.space;
			
			for( int j = 0; j < _rows; j++ ) {
				for( int i = 0; i < _cols; i++ ) {
					byte[] curByte =  new byte[5];
					int charId = GetChar(Text, i, j);
					
					if ( charId >= 32 ) {
						charId -= 32;
						for( int k = 0; k < 5; k++ ) curByte[k] = _chars[ charId, k ];
					} else if ( charId < 8 ) {
						for( int k = 0; k < 5; k++ ) curByte[k] = _customChars[ charId, k ];
					}
					
					LCD5x8Char.Draw(e.Graphics, curByte,
						new PointF( relCent.X + dx*i, relCent.Y + dy*j ), _blockColorOn, _blockColorOff);
				}
			}
			*/
			
			
		}
		
		
		
		/// <summary>
		/// Sets id'th character as given pattern (array of bytes, [rowsXcols] 8x5 or 5x8)
		/// </summary>
		/// <param name="id">New id of this character</param>
		/// <param name="custChar">Array with custom character</param>
		/// <param name="n">Size of custChar array, or number of rows (default)</param>
		public void SetCustomCharacter( byte id, byte[] custChar, byte n = 8 ) {
			
			if( n == 8 ) { // 8 bytes
				for( byte j = 0; j < 5; j++ ) _customChars[id, j] = 0;
				
				for( byte i = 0; i < 8; i++ ) {
					byte curByte = custChar[i];
					for( byte j = 0; j < 5; j++ ) {
						byte curBit = (byte)( curByte & ( 0x1 << j ) );
						_customChars[id, 4 - j] |= (byte)( ( ( (byte)curByte >> j ) & 0x1 ) << i );
					}
				}
				
			} else if ( n == 5 ) {	// 5 bytes
				for( byte i = 0; i < 5; i++ )
					_customChars[id, i] = custChar[i];
			}
			
		}
		
		
		public byte[,] _customChars = {
			{ 0x08, 0x08, 0x2A, 0x1C, 0x08 }, // ->
			{ 0x08, 0x1C, 0x2A, 0x08, 0x08 }, // <-
			{ 0xFF, 0xFF, 0xFF, 0xFF, 0xFF }, // full block
			{ 0x00, 0x00, 0x00, 0x00, 0x00 }, // 
			{ 0x00, 0x00, 0x00, 0x00, 0x00 }, // 
			{ 0x00, 0x00, 0x00, 0x00, 0x00 }, // 
			{ 0x00, 0x00, 0x00, 0x00, 0x00 }, // 
			{ 0x00, 0x00, 0x00, 0x00, 0x00 }, // 
		};
		
		static byte[,] _chars = {
			{ 0x00, 0x00, 0x00, 0x00, 0x00 }, // space
			{ 0x00, 0x00, 0x4F, 0x00, 0x00 }, // !
			{ 0x00, 0x07, 0x00, 0x07, 0x00 }, // "
			{ 0x14, 0x7F, 0x14, 0x7F, 0x14 }, // #
			{ 0x24, 0x2A, 0x7F, 0x2A, 0x12 }, // $
			{ 0x23, 0x13, 0x08, 0x64, 0x62 }, // %
			{ 0x36, 0x49, 0x55, 0x22, 0x50 }, // &
			{ 0x00, 0x05, 0x03, 0x00, 0x00 }, // '
			{ 0x00, 0x1C, 0x22, 0x41, 0x00 }, // (
			{ 0x00, 0x41, 0x22, 0x1C, 0x00 }, // )
			{ 0x14, 0x08, 0x3E, 0x08, 0x14 }, // *
			{ 0x08, 0x08, 0x3E, 0x08, 0x08 }, // +
			{ 0x00, 0x50, 0x30, 0x00, 0x00 }, // ,
			{ 0x08, 0x08, 0x08, 0x08, 0x08 }, // -
			{ 0x00, 0x60, 0x60, 0x00, 0x00 }, // .
			{ 0x20, 0x10, 0x08, 0x04, 0x02 }, // /
			{ 0x3E, 0x51, 0x49, 0x45, 0x3E }, // 0
			{ 0x00, 0x42, 0x7F, 0x40, 0x00 }, // 1
			{ 0x42, 0x61, 0x51, 0x49, 0x46 }, // 2
			{ 0x21, 0x41, 0x45, 0x4B, 0x31 }, // 3
			{ 0x18, 0x14, 0x12, 0x7F, 0x10 }, // 4
			{ 0x27, 0x45, 0x45, 0x45, 0x39 }, // 5
			{ 0x3C, 0x4A, 0x49, 0x49, 0x30 }, // 6
			{ 0x01, 0x71, 0x09, 0x05, 0x03 }, // 7
			{ 0x36, 0x49, 0x49, 0x49, 0x36 }, // 8
			{ 0x06, 0x49, 0x49, 0x29, 0x1E }, // 9
			{ 0x00, 0x36, 0x36, 0x00, 0x00 }, // :
			{ 0x00, 0x56, 0x36, 0x00, 0x00 }, // ;
			{ 0x08, 0x14, 0x22, 0x41, 0x00 }, // <
			{ 0x14, 0x14, 0x14, 0x14, 0x14 }, // =
			{ 0x00, 0x41, 0x22, 0x14, 0x08 }, // >
			{ 0x02, 0x01, 0x51, 0x09, 0x06 }, // ?
			{ 0x32, 0x49, 0x79, 0x41, 0x3E }, // @
			{ 0x7E, 0x11, 0x11, 0x11, 0x7E }, // A
			{ 0x7F, 0x49, 0x49, 0x49, 0x36 }, // B
			{ 0x3E, 0x41, 0x41, 0x41, 0x22 }, // C
			{ 0x7F, 0x41, 0x41, 0x22, 0x1C }, // D
			{ 0x7F, 0x49, 0x49, 0x49, 0x41 }, // E
			{ 0x7F, 0x09, 0x09, 0x09, 0x01 }, // F
			{ 0x3E, 0x41, 0x49, 0x49, 0x7A }, // G
			{ 0x7F, 0x08, 0x08, 0x08, 0x7F }, // H
			{ 0x00, 0x41, 0x7F, 0x41, 0x00 }, // I
			{ 0x20, 0x40, 0x41, 0x3F, 0x01 }, // J
			{ 0x7F, 0x08, 0x14, 0x22, 0x41 }, // K
			{ 0x7F, 0x40, 0x40, 0x40, 0x40 }, // L
			{ 0x7F, 0x02, 0x0C, 0x02, 0x7F }, // M
			{ 0x7F, 0x04, 0x08, 0x10, 0x7F }, // N
			{ 0x3E, 0x41, 0x41, 0x41, 0x3E }, // O
			{ 0x7F, 0x09, 0x09, 0x09, 0x06 }, // P
			{ 0x3E, 0x41, 0x51, 0x21, 0x5E }, // Q
			{ 0x7F, 0x09, 0x19, 0x29, 0x46 }, // R
			{ 0x46, 0x49, 0x49, 0x49, 0x31 }, // S
			{ 0x01, 0x01, 0x7F, 0x01, 0x01 }, // T
			{ 0x3F, 0x40, 0x40, 0x40, 0x3F }, // U
			{ 0x1F, 0x20, 0x40, 0x20, 0x1F }, // V
			{ 0x3F, 0x40, 0x38, 0x40, 0x3F }, // W
			{ 0x63, 0x14, 0x08, 0x14, 0x63 }, // X
			{ 0x07, 0x08, 0x70, 0x08, 0x07 }, // Y
			{ 0x61, 0x51, 0x49, 0x45, 0x43 }, // Z
			{ 0x00, 0x7F, 0x41, 0x41, 0x00 }, // [
			{ 0x02, 0x04, 0x08, 0x10, 0x20 }, // \
			{ 0x00, 0x41, 0x41, 0x7F, 0x00 }, // ]
			{ 0x04, 0x02, 0x01, 0x02, 0x04 }, // ^
			{ 0x40, 0x40, 0x40, 0x40, 0x40 }, // _
			{ 0x00, 0x01, 0x02, 0x04, 0x00 }, // `
			{ 0x20, 0x54, 0x54, 0x54, 0x78 }, // a
			{ 0x7F, 0x48, 0x44, 0x44, 0x38 }, // b
			{ 0x38, 0x44, 0x44, 0x44, 0x20 }, // c
			{ 0x38, 0x44, 0x44, 0x48, 0x7F }, // d
			{ 0x38, 0x54, 0x54, 0x54, 0x18 }, // e
			{ 0x08, 0x7E, 0x09, 0x01, 0x02 }, // f
			{ 0x0C, 0x52, 0x52, 0x52, 0x3E }, // g
			{ 0x7F, 0x08, 0x04, 0x04, 0x78 }, // h
			{ 0x00, 0x44, 0x7D, 0x40, 0x00 }, // i
			{ 0x20, 0x40, 0x44, 0x3D, 0x00 }, // j
			{ 0x7F, 0x10, 0x28, 0x44, 0x00 }, // k
			{ 0x00, 0x41, 0x7F, 0x40, 0x00 }, // l
			{ 0x7C, 0x04, 0x18, 0x04, 0x78 }, // m
			{ 0x7C, 0x08, 0x04, 0x04, 0x78 }, // n
			{ 0x38, 0x44, 0x44, 0x44, 0x38 }, // o
			{ 0x7C, 0x14, 0x14, 0x14, 0x08 }, // p
			{ 0x08, 0x14, 0x14, 0x18, 0x7C }, // q
			{ 0x7C, 0x08, 0x04, 0x04, 0x08 }, // r
			{ 0x48, 0x54, 0x54, 0x54, 0x20 }, // s
			{ 0x04, 0x3F, 0x44, 0x40, 0x20 }, // t
			{ 0x3C, 0x40, 0x40, 0x20, 0x7C }, // u
			{ 0x1C, 0x20, 0x40, 0x20, 0x1C }, // v
			{ 0x3C, 0x40, 0x30, 0x40, 0x3C }, // w
			{ 0x44, 0x28, 0x10, 0x28, 0x44 }, // x
			{ 0x0C, 0x50, 0x50, 0x50, 0x3C }, // y
			{ 0x44, 0x64, 0x54, 0x4C, 0x44 }, // z
			{ 0x00, 0x08, 0x36, 0x41, 0x00 }, // {
			{ 0x00, 0x00, 0x7F, 0x00, 0x00 }, // |
			{ 0x00, 0x41, 0x36, 0x08, 0x00 }, // }
			{ 0x08, 0x08, 0x2A, 0x1C, 0x08 }, // ->
			{ 0x08, 0x1C, 0x2A, 0x08, 0x08 }, // <-
			{ 0xFF, 0xFF, 0xFF, 0xFF, 0xFF } // full block
		};
		
		
		
	}
}



/*
		void LCDDisplayPaint(object sender, PaintEventArgs e)
		{
			
			Rectangle r1 = GetInnerSpace();
			
			PointF relCent = new PointF(10, 10); //r1.X + r1.Width/2, r1.Y + r1.Height/2 
			
			e.Graphics.FillRectangle(new SolidBrush(_background), r1); //_background
			
			float dx = 6*LCD5x8Char.blockSize + 5*LCD5x8Char.space;
			float dy = 9*LCD5x8Char.blockSize + 8*LCD5x8Char.space;
			
			for( int j = 0; j < _rows; j++ ) {
				for( int i = 0; i < _cols; i++ ) {
					byte[] curByte =  new byte[5];
					int charId = GetChar(Text, i, j);
					
					if ( charId >= 32 ) {
						charId -= 32;
						for( int k = 0; k < 5; k++ ) curByte[k] = _chars[ charId, k ];
					} else if ( charId < 8 ) {
						for( int k = 0; k < 5; k++ ) curByte[k] = _customChars[ charId, k ];
					}
					
					LCD5x8Char.Draw(e.Graphics, curByte,
						new PointF( relCent.X + dx*i, relCent.Y + dy*j ), _blockColorOn, _blockColorOff);
				}
			}
			
			
		}
 */