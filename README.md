# VisBox
Library with basic SCADA components to visualize states of simple as well as complex processes


Tester's Form has few easter eggs as a presentation of VisBox. GO ahead and try it out!\
![VisBox's Tester app](imgs/VisBoxsTester_main.jpg)

# Main goal

To create simple and lightweight box of controls to visualize values, mainly between 0.0f and 1.f.
During the development of other applications, specific controls were implemented as needed, e.g. Plot with NmeaLogViewer.

# List of controls

Same icons were added to dll:
1. ![AnalogMeter](VisBox/imgs/icon_AnalogMeter.bmp) *AnalogMeter* (Gauge like control)
2. ![Bar](VisBox/imgs/icon_Bar.bmp) *Bar* - yet another ProgressBar-like control
3. ![ControlKnob](VisBox/imgs/icon_ControlKnob.bmp) *ControlKnob* - just a knob, nothing special here... or not?
4. ![DisplaySegment](VisBox/imgs/icon_DisplaySegment.bmp) *7 segment display*
5. ![Display14Segment](VisBox/imgs/icon_Display14Segment.bmp) *14 segment display*
6. ![Lamp](VisBox/imgs/icon_Lamp.bmp) *Lamp*
7. ![LCDDisplay](VisBox/imgs/icon_LCDDisplay.bmp) *LcdDisplay* - displays array of 5x8 characters
8. ![Plot](VisBox/imgs/icon_Plot.bmp) *Plot* - for time series presentation and more
9. ![PushButton](VisBox/imgs/icon_PushButton.bmp) *PushButton* - only one button can be pressed at a time (from given group via *PushButtonManager*)
10. ![Switch](VisBox/imgs/icon_Switch.bmp) *Switch* - dual-state "rocky" switch
11. *TreeDetailsView* - Tree list view with extra details on the right
12. ![ZipBar](VisBox/imgs/icon_ZipBar.bmp) *ZipBar*

# Good to know
Basically this toolbox was inspired by SCADA development tools, which part of theirs tool sets can be loaded to C# application. Unfortunately many of them were too slow or were painted in a buggy way.
So I decided to implement my own, with those which I really needed the most.

Main rule during painting was to store "static part" of a control as local Bitmap per each instance and redrawing only "dynamic part", like arrow in AnalogMeter or "ControlKnob". Thanks to that operation the process of Painting was decreased, so it can still be proceeded on CPU only (even for Plot with huge dataset's and his optimizations).

That "static part" is updated only after 0.5 second delay for few events, so frequent property changes (of size, FlatStyle, Text and so on) are not smoothly painted as "dynamic parts".
