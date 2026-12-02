using System;
using System.Collections.Generic;
using System.Text;

namespace L_System
{
    internal static class FrameDrawler
    {
        public static Bitmap Draw(string path, Turtle turtle, float inputStep, float inputAngle, float stepDivider, Point begin)
        {
            turtle.Clear();
            turtle.Rotate = 270;
            Stack<Tuple<PointF, float, Color>> stack = new Stack<Tuple<PointF, float, Color>>();
            float step = inputStep;
            float angle = inputAngle;
            Size bitmapSize = turtle.Image.Size;
            PointF beginPoint = new PointF(begin.X, begin.Y);
            turtle.GoTo(beginPoint);
            turtle.PenDown();
            foreach (char command in path)
            {
                if (command == 'F')
                {
                    turtle.Forward(step);
                }
                else if (command == 'f')
                {
                    bool penState = turtle.IsPenDown;
                    turtle.PenUp();
                    turtle.Forward(step);
                    turtle.IsPenDown = penState;
                }
                else if (command == '-')
                {
                    turtle.Right(angle);
                }
                else if (command == '+')
                {
                    turtle.Left(angle);
                }
                else if (command == '[')
                {
                    stack.Push(Tuple.Create(turtle.Position, turtle.Rotate, turtle.PenColor));
                    step = step / stepDivider;
                }
                else if (command == ']')
                {
                    bool penState = turtle.IsPenDown;
                    turtle.PenUp();
                    var stackItem = stack.Pop();
                    turtle.GoTo(stackItem.Item1);
                    turtle.Rotate = stackItem.Item2;
                    turtle.PenColor = stackItem.Item3;
                    turtle.IsPenDown = penState;
                    step = step * stepDivider;
                }
                else if (command == 'R')
                {
                    turtle.PenColor = Color.Red;
                }
                else if (command == 'G')
                {
                    turtle.PenColor = Color.Green;
                }
                else if (command == 'B')
                {
                    turtle.PenColor = Color.Blue;
                }
                else if (command == 'K')
                {
                    turtle.PenColor = Color.Black;
                }
            }
            turtle.PenUp();
            GC.Collect();
            return turtle.Image;
        }
    }
}
