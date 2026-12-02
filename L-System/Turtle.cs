using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using System.Text;

namespace L_System
{
    internal class Turtle
    {
        private PointF position;
        private float rotate;
        private static Size defaultSize = new Size(128, 128);
        private Bitmap bitmap = new Bitmap(defaultSize.Width, defaultSize.Height);
        private bool isPenDown = false;
        private Color color = Color.Black;
        private float widthLine = 1;
        private Graphics g;
        public Bitmap Image
        {
            get { return bitmap; } 
        }
        public PointF Position
        {
            get { return position; }
            set { position = value; }
        }
        public float Rotate
        {
            get { return rotate; }
            set { rotate = value; }
        }
        public bool IsPenDown
        {
            get { return isPenDown; }
            set { isPenDown = value; }
        }
        public float WidthLine
        {
            get { return widthLine; }
            set { widthLine = value; }
        }
        public Color PenColor
        {
            get { return color; }
            set { color = value; }
        }
        const double DegToRad = Math.PI / 180.0;
        public Turtle(Point position, float rotate)
        {
            this.position = position;
            this.rotate = rotate;
            g = Graphics.FromImage(bitmap);
            g.Clear(Color.White);
        }
        public Turtle()
        {
            this.rotate = 0;
            this.position = new Point(0, 0);
            g = Graphics.FromImage(bitmap);
            g.Clear(Color.White);
        }
        public void SetNewBitmap(Size size)
        {
            bitmap = new Bitmap(size.Width, size.Height);
            g = Graphics.FromImage(bitmap);
            g.Clear(Color.White);
        }
        public void Forward(float step)
        {
            PointF newPosition = new PointF(position.X + step * (float)Math.Cos(DegToRad * rotate), position.Y + step * (float)Math.Sin(DegToRad * rotate));
            this.GoTo(newPosition);
        }
        public void Right(float rotate)
        {
            this.rotate += rotate;
            this.rotate = this.rotate % 360;
        }
        public void Left(float rotate)
        {
            this.rotate -= rotate;
            this.rotate = this.rotate % 360;
        }
        public void PenUp()
        {
            isPenDown = false;
        }
        public void PenDown()
        {
            isPenDown = true;
        }
        public void GoTo(PointF newPosition)
        {
            if (isPenDown)
            {
                using (Pen pen = new Pen(color, widthLine))
                {
                    g.DrawLine(pen, position, newPosition);
                }
            }
            position = newPosition;
        }
        public void Clear()
        {
            g.Clear(Color.White);
        }
    }
}
