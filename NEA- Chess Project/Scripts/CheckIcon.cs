using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project.Scripts
{
    internal class CheckIcon : Pieces
    {
        public CheckIcon(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }

        public override void Moves() { }

        public override int GetValue()
        {
            return 0;
        }
    }
}
