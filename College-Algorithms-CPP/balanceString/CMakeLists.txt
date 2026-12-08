cmake_minimum_required(VERSION 3.25)
project(balanceString LANGUAGES CXX)

# --- C++23 -----------------------------------------------------------
set(CMAKE_CXX_STANDARD 23)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

# compile_commands.json для clangd (в папке сборки)
set(CMAKE_EXPORT_COMPILE_COMMANDS ON)

# --- цель -------------------------------------------------------------
add_executable(balanceString src/main.cpp)

# --- предупреждения ---------------------------------------------------
if (MSVC)
    target_compile_options(balanceString PRIVATE /W4 /utf-8)
    # MSVC не имеет /std:c++23, для <print> нужен latest
    target_compile_options(balanceString PRIVATE /std:c++latest)
else()
    target_compile_options(balanceString PRIVATE -Wall -Wextra -Wpedantic)
endif()
