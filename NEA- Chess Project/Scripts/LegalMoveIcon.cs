using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project.Scripts
{
    internal class LegalMoveIcon : Pieces
    {
        public LegalMoveIcon(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }

        public override void Moves() { }

        public override int GetValue()
        {
            return 0;
        }
    }
}
