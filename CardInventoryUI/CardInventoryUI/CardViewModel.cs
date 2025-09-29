using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using MtgApiManager.Lib.Model;

namespace CardInventoryUI
{
    public class CardViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Card> Cards { get; } = new();

        private Card _selectedCard;
        public Card SelectedCard
        {
            get => _selectedCard;
            set
            {
                if (_selectedCard != value)
                {
                    _selectedCard = value;
                    System.Diagnostics.Debug.WriteLine($"Row selected: {_selectedCard?.Name}");
                    OnPropertyChanged(nameof(SelectedCard));
                    CardDrawRequested?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public ICommand DrawCardCommand { get; }

        public CardViewModel()
        {
            DrawCardCommand = new Command<Card>(OnDrawCard);
        }

        private void OnDrawCard(Card card)
        {
            SelectedCard = card;
        }

        public event EventHandler CardDrawRequested;
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }

}
