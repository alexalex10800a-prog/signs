using System;
using System.Drawing;

namespace signs_course_project
{
    public class SignItem
    {
        public string Word { get; set; }
        public string Description { get; set; }
        public Image SmallImage { get; set; }
        public Image LargeImage { get; set; }

        public SignItem(string word, string description, Image smallImage, Image largeImage)
        {
            Word = word;
            Description = description;
            SmallImage = smallImage;
            LargeImage = largeImage;
        }
    }
}
