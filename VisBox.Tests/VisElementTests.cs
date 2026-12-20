/*
 * Created by SharpDevelop.
 * User: AdamS-0
 * Date: 20.12.2026
 * Time: 08:52
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;
using NUnit.Framework;

namespace VisBox.Tests {
    
    [TestFixture]
    public class VisElementTests {
        
        [Test]
        public void Test_InitStateAsFalse() {
            VisElement element = new VisElement();
            Assert.AreEqual( false, element.GetState() );
        }
        
        [Test]
        public void Test_TurnOn() {
            VisElement element = new VisElement();
            element.On();
            Assert.AreEqual( true, element.GetState() );
        }
        
        [Test]
        public void Test_TurnOff() {
            VisElement element = new VisElement();
            
            element.On();
            Assert.AreEqual( true, element.GetState() );
            element.Off();
            Assert.AreEqual( false, element.GetState() );
        }
        
        
        [Test]
        public void Test_Toggle() {
            VisElement element = new VisElement();
            
            element.Toggle();
            Assert.AreEqual( true, element.GetState() );
            element.Toggle();
            Assert.AreEqual( false, element.GetState() );
            element.Toggle();
            Assert.AreEqual( true, element.GetState() );
        }
        
        [Test]
        public void Test_InitValueAtStart() {
            VisElement element = new VisElement();
            Assert.AreEqual( 0, element.Value );
        }
        
        
        
        [Test]
        public void Test_Value_staysInRange_0_to_1() {
            VisElement element = new VisElement();
            
            element.Value = 0.5f;
            Assert.AreEqual( 0.5f, element.Value );
            
            element.Value = 0.1f;
            Assert.AreEqual( 0.1f, element.Value );
            
            element.Value = 1.2f;
            Assert.AreEqual( 1.0f, element.Value );
            
            element.Value = -0.3f;
            Assert.AreEqual( 0.0f, element.Value );
        }
        
        [Test]
        public void Test_GetScaledValue_onlyMaxGiven() {
            VisElement element = new VisElement();
            Assert.AreEqual( 0, element.GetScaledValue(100) );
            
            element.Value = 0.5f;
            Assert.AreEqual( 50, element.GetScaledValue(100) );
            
            element.Value = 0.99f;
            Assert.AreEqual( 99, element.GetScaledValue(100) );
            
            element.Value = 1.2f;
            Assert.AreEqual( 100, element.GetScaledValue(100) );
        }
        
        [Test]
        public void Test_GetScaledValue() {
            VisElement element = new VisElement();
            Assert.AreEqual( 0, element.GetScaledValue(0, 100) );
            
            element.Value = 0.5f;
            Assert.AreEqual( 75, element.GetScaledValue(50, 100) );
            
            element.Value = 0.99f;
            Assert.AreEqual( 0, element.GetScaledValue(0, 1) );
            Assert.AreEqual( 0.99f, element.GetScaledValue(0, 1.0f) );
            
            element.Value = 1.2f;
            Assert.AreEqual( 0.01f, element.GetScaledValue(0, 0.01f) );
        }
        
        [Test]
        public void Test_GetInnserScape() {
            VisElement element = new VisElement();
            element.Width = 100;
            element.Height = 50;
            
            Assert.AreEqual( new Rectangle(0, 0, 100, 50).ToString(), element.GetInnerRectToDraw().ToString() );
            
            element.Padding = new Padding( 10, 8, 0, 0);
            Assert.AreEqual( new Rectangle(10, 8, 90, 42).ToString(), element.GetInnerRectToDraw().ToString() );
            
            element.Padding = new Padding( 10, 8, 2, 3);
            Assert.AreEqual( new Rectangle(10, 8, 88, 39).ToString(), element.GetInnerRectToDraw().ToString() );
            
            element.BorderWidth = 1;
            Assert.AreEqual( new Rectangle(11, 9, 86, 37).ToString(), element.GetInnerRectToDraw().ToString() );
            
            element.BorderWidth = 5;
            Assert.AreEqual( new Rectangle(15, 13, 78, 29).ToString(), element.GetInnerRectToDraw().ToString() );
            
        }
        
        [Test]
        public void Test_GetInnerSpace2Draw() {
            VisElement element = new VisElement();
            element.Width = 100;
            element.Height = 50;
            Assert.AreEqual( new Rectangle(0, 0, 100, 50).ToString(), element.GetInnerRectToDraw().ToString() );
            
            element.FlatStyle = VisBox.VisElement.VisFlatStyle.Flat;
            Assert.AreEqual( new Rectangle(0, 0, 100, 50).ToString(), element.GetInnerRectToDraw().ToString() );
            
            element.FlatStyle = VisBox.VisElement.VisFlatStyle.Collapsed;
            Assert.AreEqual( new Rectangle(5, 5, 100 - 4 - 6, 50 - 4 - 6).ToString(), element.GetInnerRectToDraw().ToString() );
            
            element.FlatStyle = VisBox.VisElement.VisFlatStyle.Popup;
            Assert.AreEqual( new Rectangle(5, 5, 100 - 4 - 6, 50 - 4 - 6).ToString(), element.GetInnerRectToDraw().ToString() );
        }
        
    }
}
