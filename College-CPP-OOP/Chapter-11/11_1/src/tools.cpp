#include "../include/tools.hpp"

#include <cstdlib>
#include <exception>
#include <iostream>
#include <stdexcept>
#include <string>
#include <print>
#include <utility>

auto Tools::inputString(std::string message) -> std::string
{
	std::string input;
	std::println("{}",message);
	std::getline(std::cin, input);
	return input;
}

auto Tools::inputString() -> std::string
{
	return inputString("");
}

auto Tools::inputInt(std::string message) -> int
{
	try
	{
		return std::stoi(inputString(std::move(message)));
	}
	catch (const std::exception &e)
	{
		std::cerr << e.what() << '\n';
		return EXIT_FAILURE;
	}
}

auto Tools::inputInt() -> int
{
	return inputInt("");
}

auto Tools::inputChar(std::string message) -> char
{
	const std::string str = inputString(std::move(message));
	return str.empty() ? '\0' : str.at(0);
}

auto Tools::inputChar() -> char
{
	return inputChar("");
}

auto Tools::inputDouble(std::string message) -> double
{
	try
	{
		return std::stod(inputString(std::move(message)));
	}
	catch (const std::exception &e)
	{
		std::cerr << e.what() << '\n';
		throw std::invalid_argument("Error: invalid double input");
	}
}

auto Tools::inputDouble() -> double
{
	try
	{
		return std::stod(inputString(""));
	}
	catch (const std::exception &e)
	{
		std::cerr << e.what();
		return EXIT_FAILURE;
	}
}