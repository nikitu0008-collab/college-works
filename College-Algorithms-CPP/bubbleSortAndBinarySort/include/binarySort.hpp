#pragma once
#include <cstdint>
#include <vector>

using u32 = uint32_t;

[[nodiscard]] auto binary(std::vector<u32>& array) noexcept -> const void;