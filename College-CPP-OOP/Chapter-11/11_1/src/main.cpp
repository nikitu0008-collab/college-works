#include <cstdlib>
#include <print>
#include <string>

#include "../include/tools.hpp"

auto main() -> int
{
	// пример использования Tools
	const std::string name = Tools::inputString("Enter name: ");
	std::println("Hello, {}!",name);

	const int age = Tools::inputInt("Enter age: ");
	std::println("Age: {}", age);

	return EXIT_SUCCESS;
}