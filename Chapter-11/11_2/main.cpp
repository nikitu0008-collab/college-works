#include <ctime>
#include <iostream>
#include <memory>
#include <string>
#include <utility>
#include <vector>
#include <algorithm>
#include <cstdlib>
#include <print>

class Dice
{
public:
	explicit Dice(int faces) : faces_(faces) {};
	Dice() : Dice(6) {}
	~Dice(){};
	[[nodiscard]] auto drop() const -> int { return (rand() % faces_) + 1; }
private:
	int faces_;
};

class Player
{
public:
	Player(int size) : inventory_size_(size) {}
	~Player(){};
	auto grabDice(std::vector<std::unique_ptr<Dice>> &table) -> void
	{
		if (inventory_size_ <= dices_.size())
		{
			std::println("Нет места");
			return;
		}
		if (table.empty())
		{
			std::println("Not table, table == empty");
			return;
		}
		dices_.push_back(std::move(table.back()));
		table.pop_back();
	}
	auto dropDice() -> int 
	{
		return dices_.at(rand() % dices_.size())->drop();
	}
	auto placeDice(std::vector<std::unique_ptr<Dice>> &table) -> void
	{
		table.push_back(std::move(dices_.back()));
		dices_.pop_back();
	}
	auto printInfo() -> void
	{
		std::println("player: {}, inventory: {} \\ inventory size: {}", this, dices_.size(), inventory_size_);
		for (size_t i = 0; i < dices_.size(); i++){
			std::cout << i << " " << &dices_.at(i) << " " << dices_.at(i)->drop() << std::endl;
		}
	}
private:
	std::vector<std::unique_ptr<Dice>> dices_;
	int inventory_size_;
};

static auto printTable(std::vector<std::unique_ptr<Dice>> &table) -> void
{
	std::println("{}", &table);
}

auto main() -> int
{
	srand(time(nullptr));
	std::vector<std::unique_ptr<Dice>> table0, table1;
	Player p0 = Player(5);
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	table0.emplace_back(std::make_unique<Dice>());
	printTable(table0);
	p0.grabDice(table0);
	p0.grabDice(table0);
	p0.grabDice(table0);
	p0.grabDice(table0);
	p0.grabDice(table0);
	p0.placeDice(table1);
	p0.placeDice(table1);
	p0.grabDice(table0);
	p0.grabDice(table0);
	p0.printInfo();
	printTable(table1);
	return EXIT_SUCCESS;
}
