cmake_minimum_required(VERSION 3.16)
project(RockPaperScissors LANGUAGES CXX)

function(configure_target target)
    target_compile_features(${target} PRIVATE cxx_std_17)
    set_target_properties(${target} PROPERTIES CXX_EXTENSIONS OFF)
    if(MSVC)
        target_compile_options(${target} PRIVATE /W4 /permissive- /utf-8)
    else()
        target_compile_options(${target} PRIVATE -Wall -Wextra -Wpedantic)
    endif()
endfunction()

add_executable(rps src/main.cpp src/game.hpp)
configure_target(rps)

include(CTest)
if(BUILD_TESTING)
    add_executable(rules_tests tests/rules.cpp)
    target_include_directories(rules_tests PRIVATE src)
    configure_target(rules_tests)
    add_test(NAME rules COMMAND rules_tests)

    add_test(NAME console COMMAND "${CMAKE_COMMAND}"
        "-DGAME=$<TARGET_FILE:rps>" -P "${CMAKE_CURRENT_SOURCE_DIR}/tests/console.cmake")
endif()
