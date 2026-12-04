#pragma once

#include <string>
#include <vector>
#include <cstddef>

class Tools
{
public:
	static auto inputString(std::string message) -> std::string;
	static auto inputString() -> std::string;

	static auto inputInt(std::string message) -> int;
	static auto inputInt() -> int;

	static auto inputChar(std::string message) -> char;
	static auto inputChar() -> char;

	static auto inputDouble(std::string message) -> double;
	static auto inputDouble() -> double;

	template <typename class_type, typename return_type>
	
	static auto getVectorFastSort(std::vector<class_type> &vector,
		return_type (class_type::*f)()) -> std::vector<class_type>
	{
		if (vector.size() < 2){
			return vector;
		}

		const std::size_t mid = vector.size() / 2;
		const return_type pivot_value = (vector.at(mid).*f)();

		std::vector<class_type> left, right, equal = {vector.at(mid)};

		for (std::size_t i = 0; i < vector.size(); i++)
		{
			if (i == mid){
				continue;
			}

			const return_type key = (vector.at(i).*f)();

			if (key < pivot_value){
				left.push_back(vector.at(i));
			}
			else if (key > pivot_value){
				right.push_back(vector.at(i));
			}
			else{
				equal.push_back(vector.at(i));
			}
		}

		std::vector<class_type> sorted_left = getVectorFastSort(left, f);
		std::vector<class_type> sorted_right = getVectorFastSort(right, f);

		std::vector<class_type> result;
		result.reserve(sorted_left.size() + equal.size() + sorted_right.size());
		result.insert(result.end(), sorted_left.begin(), sorted_left.end());
		result.insert(result.end(), equal.begin(), equal.end());
		result.insert(result.end(), sorted_right.begin(), sorted_right.end());

		return result;
	}
};