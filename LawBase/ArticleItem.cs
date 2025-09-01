using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LawBase
{
    internal class ArticleItem
    {
        public int Id { get; }
        public string DisplayText { get; }

        public ArticleItem(int id, string displayText)
        {
            Id = id;
            DisplayText = displayText;
        }

        public override string ToString() => DisplayText;

    }
}
