using System;
using FastColoredTextBoxNS.Types;
using Xunit;

namespace FastColoredTextBoxNS.Tests
{
    /// <summary>
    /// PlaceToPosition / PositionToPlace used to walk every line from 0 on each call; they now
    /// keep a per-version prefix table and binary-search it. These pin the mapping itself.
    /// </summary>
    public class PlaceConversionTests
    {
        private static FastColoredTextBox NewBox(string text)
        {
            var tb = new FastColoredTextBox { Multiline = true };
            tb.Text = text;
            return tb;
        }

        [Fact]
        public void PlaceToPosition_CountsLinesWithNewLine()
        {
            var tb = NewBox("ab\ncde\n");
            int nl = Environment.NewLine.Length;

            Assert.Equal(0, tb.PlaceToPosition(new Place(0, 0)));
            Assert.Equal(2, tb.PlaceToPosition(new Place(2, 0)));
            Assert.Equal(2 + nl, tb.PlaceToPosition(new Place(0, 1)));
            Assert.Equal(5 + nl, tb.PlaceToPosition(new Place(3, 1)));
            Assert.Equal(5 + nl * 2, tb.PlaceToPosition(new Place(0, 2)));
        }

        [Fact]
        public void PositionToPlace_ClampsInsideNewLineToLineEnd()
        {
            var tb = NewBox("ab\ncde\n");
            int nl = Environment.NewLine.Length;

            Assert.Equal(new Place(0, 0), tb.PositionToPlace(0));
            Assert.Equal(new Place(2, 0), tb.PositionToPlace(2));
            Assert.Equal(new Place(2, 0), tb.PositionToPlace(2 + nl - 1));
            Assert.Equal(new Place(0, 1), tb.PositionToPlace(2 + nl));
            Assert.Equal(new Place(1, 1), tb.PositionToPlace(3 + nl));
        }

        [Fact]
        public void EveryPlace_RoundTripsThroughPosition()
        {
            var tb = NewBox("alpha\nbeta\n\ngamma\n");
            for (int line = 0; line < tb.LinesCount; line++)
            {
                int count = tb[line].Count;
                for (int ch = 0; ch <= count; ch++)
                {
                    var place = new Place(ch, line);
                    Assert.Equal(place, tb.PositionToPlace(tb.PlaceToPosition(place)));
                }
            }
        }
    }
}
