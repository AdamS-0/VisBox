/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 20.12.2026
 * Time: 09:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Windows.Forms;
using NUnit.Framework;

namespace VisBox.Tests {
    /// <summary>
    /// Description of ControlKnobTests.
    /// </summary>
    public class ControlKnobTests {
        [Test]
        public void Test_ValueZeroAtStart() {
            ControlKnob knob = new ControlKnob();
            Assert.AreEqual( 0, knob.Value );
        }
        
        [Test]
        public void Test_MouseWheel() {
            ControlKnob knob = new ControlKnob();
            Assert.AreEqual( 0, knob.Value );
            knob.Incrementer = 0.05f;
            
            knob.MouseWheeled( 10 );
            Assert.AreEqual( 0.05f, knob.Value );
            knob.MouseWheeled( 5 );
            Assert.AreEqual( 0.10f, knob.Value );
            
            knob.MouseWheeled( -15 );
            Assert.AreEqual( 0.05f, knob.Value );
            knob.MouseWheeled( -5 );
            Assert.AreEqual( 0.0f, knob.Value );
            knob.MouseWheeled( -5 );
            Assert.AreEqual( 0.0f, knob.Value );
        }
    }
}
