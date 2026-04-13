using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NTIH.WPF.Controls
{
    public class NumericBox : TextBox
    {
        static NumericBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericBox), new FrameworkPropertyMetadata(typeof(NumericBox)));
        }

        public NumericBox()
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var numberFormat = culture.NumberFormat;

            _decimalSeparator = numberFormat.NumberDecimalSeparator;

            char[] allNativeDigits = [.. numberFormat.NativeDigits.SelectMany(x => x.ToCharArray())];
            _zeroCharacter = numberFormat.NativeDigits[0];
            _allValidCharacters = [.. numberFormat.NegativeSign, .. numberFormat.NumberDecimalSeparator, .. numberFormat.NumberGroupSeparator, .. allNativeDigits];
            _allValidCharacters.Sort();
        }

        private readonly string _zeroCharacter;
        private readonly char[] _allValidCharacters;
        private readonly string _decimalSeparator;

        protected override void OnTextInput(TextCompositionEventArgs e)
        {
            // If the input comes from anithing other than the physical keyboard, Binding conversion logik will handle it from this point.
            if (e.Device != Keyboard.PrimaryDevice)
            {
                base.OnTextInput(e);
                return;
            }

            var input = e.Text;

            if (input.Any(inputCharacter => !IsValidNumberCharacter(inputCharacter)))
            {
                e.Handled = true;
                return;
            }

            var inputContainsDecimalSeparator = input.Contains(_decimalSeparator);

            if (inputContainsDecimalSeparator)
            {
                if (Text.Contains(_decimalSeparator) && !Text.Substring(SelectionStart, SelectionLength).Contains(_decimalSeparator))
                {
                    CaretIndex = Text.IndexOf(_decimalSeparator) + _decimalSeparator.Length;
                    e.Handled = true;
                    return;
                }
            }

            base.OnTextInput(e);

            if (inputContainsDecimalSeparator)
            {
                if (!TryAddDecimalSeparatorToText()) return;

                Text += _zeroCharacter;
                CaretIndex = Text.IndexOf(_decimalSeparator) + _decimalSeparator.Length;
                Select(CaretIndex, Text.Length);
            }
        }

        private bool TryAddDecimalSeparatorToText()
        {
            if (!Text.Contains(_decimalSeparator)) Text += _decimalSeparator;

            // If the Text does not contain a decimal separator at this point,
            // the Binding of the text property is set to update the source immediately and its format does not allow decimals.
            return Text.Contains(_decimalSeparator);
        }

        private bool IsValidNumberCharacter(char character)
        {
            if (char.IsWhiteSpace(character)) return false;

            return Array.BinarySearch(_allValidCharacters, character) >= 0;
        }
    }
}
