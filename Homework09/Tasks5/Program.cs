namespace Tasks5;

class Program {
    static void Main(string[] args) {
        //Task d
        Auction auction = new Auction("Vintage guitar", 100, 10);
        ConsoleLogger logger = new ConsoleLogger(auction);
        AutoBidder Anna = new AutoBidder("Anna", 180, auction);
        AutoBidder Ben = new AutoBidder("Ben", 150, auction);

        auction.PlaceBid("Anna", 100);
        auction.PlaceBid("Ben", 110);
        auction.Close();
    }
}

//Task a
public class Auction {
    public string Item { get; }
    public decimal StartPrice { get; }
    public decimal Step { get; }
    public string? Leader { get; private set; }
    public decimal CurrentPrice { get; private set; }
    public bool Closed { get; private set; }
    public event BidHandler? BidPlaced;
    public event OutbidHandler? Outbid;
    public event EndedHandler? Ended;

    public Auction(string item, decimal startPrice, decimal step) {
        Item = item;
        StartPrice = startPrice;
        Step = step;
        CurrentPrice = startPrice;
    }

    public bool PlaceBid(string bidder, decimal amount) {
        if (Closed || bidder == Leader) 
            return false;

        decimal minBid = Leader == null ? StartPrice : CurrentPrice + Step;
        if (amount < minBid)
            return false;

        string? previousLeader = Leader;
        decimal previousAmount = CurrentPrice;
        Leader = bidder;
        CurrentPrice = amount;
        
        BidPlaced?.Invoke(this, new BidEventArgs(bidder, amount));
        if (previousLeader != null)
            Outbid?.Invoke(this, new OutbidEventArgs(previousLeader, previousAmount, amount));
        return true;
    }

    public void Close() {
        if (Closed)
            return;
        Closed = true;
        Ended?.Invoke(this, new AuctionEndedEventArgs(Item, Leader, CurrentPrice));
    }
    
}

//Task b
public class AutoBidder {
    public string Name { get; }
    public decimal MaxMoney { get; }
    private readonly Auction _auction;
    public AutoBidder(string name, decimal maxMoney, Auction auction) {
        Name = name;
        MaxMoney = maxMoney;
        _auction = auction;
        _auction.Outbid += OnOutbid;
    }

    private void OnOutbid(object sender, OutbidEventArgs e) {
        if (e.PreviousLeader != Name)
            return;
        decimal nextBid = e.NewAmount + _auction.Step;
        if (nextBid <= MaxMoney)
            _auction.PlaceBid(Name, nextBid);
        else {
            Console.WriteLine($"{Name} gives up (limit: {MaxMoney})");
            _auction.Outbid -= OnOutbid;
        }
    }
}

//Task c
public class ConsoleLogger {
    public ConsoleLogger(Auction auction) {
        auction.BidPlaced += (s, e) => Console.WriteLine($"[bid] {e.Bidder} -> {e.Amount}");
        auction.Outbid += (s, e) => Console.WriteLine($"[outbid] {e.PreviousLeader} ({e.PreviousAmount} -> {e.NewAmount})");
        auction.Ended += (s, e) => Console.WriteLine($"[ended] {e.Item} | Winner: {e.Winner ?? "None"} | Price: {e.FinalPrice}");
    }
}


public class BidEventArgs : EventArgs {
    public string Bidder { get; }
    public decimal Amount { get; }

    public BidEventArgs(string bidder, decimal amount) {
        Bidder = bidder;
        Amount = amount;
    }
}

public class OutbidEventArgs : EventArgs {
    public string PreviousLeader { get; }
    public decimal PreviousAmount { get; }
    public decimal NewAmount { get; }

    public OutbidEventArgs(string previousLeader, decimal previousAmount, decimal newAmount) {
        PreviousLeader = previousLeader;
        PreviousAmount = previousAmount;
        NewAmount = newAmount;
    }
}

public class AuctionEndedEventArgs : EventArgs {
    public string Item { get; }
    public string? Winner { get; }
    public decimal FinalPrice { get; }

    public AuctionEndedEventArgs(string item, string? winner, decimal finalPrice) {
        Item = item;
        Winner = winner;
        FinalPrice = finalPrice;
    }
}

public delegate void BidHandler(object sender, BidEventArgs e);
public delegate void OutbidHandler(object sender, OutbidEventArgs e);
public delegate void EndedHandler(object sender, AuctionEndedEventArgs e);