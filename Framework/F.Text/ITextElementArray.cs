using System;

namespace F.Text {
    /// <summary>
    /// Interface for a text element to which other objects can be added.
    /// </summary>
    /// <seealso cref="T:F.Text.Phrase"/>
    /// <seealso cref="T:F.Text.Paragraph"/>
    /// <seealso cref="T:F.Text.Section"/>
    /// <seealso cref="T:F.Text.ListItem"/>
    /// <seealso cref="T:F.Text.Chapter"/>
    /// <seealso cref="T:F.Text.Anchor"/>
    /// <seealso cref="T:F.Text.Cell"/>
    public interface ITextElementArray : IElement {
        /// <summary>
        /// Adds an object to the TextElementArray.
        /// </summary>
        /// <param name="o">an object that has to be added</param>
        /// <returns>true if the addition succeeded; false otherwise</returns>
        bool Add(Object o);
    }
}
