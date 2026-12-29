# mmdbullet: MMD physics for SekaiMV's stand-ins (Assets/Plugins/x86_64/mmdbullet.dll), on Bullet 3.25 (zlib licence).
# BULLET_SRC is the src folder of https://github.com/bulletphysics/bullet3/archive/refs/tags/3.25.tar.gz
# (only LinearMath, BulletCollision, BulletDynamics are used).
#   cmake -S . -B build -G "Visual Studio 17 2022" -A x64 -DBULLET_SRC=<bullet3-3.25/src>
#   cmake --build build --config Release
cmake_minimum_required(VERSION 3.15)
project(mmdbullet CXX)

set(CMAKE_CXX_STANDARD 14)
set(CMAKE_MSVC_RUNTIME_LIBRARY "MultiThreaded")
set(CMAKE_POSITION_INDEPENDENT_CODE ON)
set(CMAKE_CXX_VISIBILITY_PRESET hidden)

if(NOT BULLET_SRC)
	message(FATAL_ERROR "Set BULLET_SRC to bullet3-3.25/src")
endif()

file(GLOB_RECURSE BULLET_SOURCES
	${BULLET_SRC}/LinearMath/*.cpp
	${BULLET_SRC}/BulletCollision/*.cpp
	${BULLET_SRC}/BulletDynamics/*.cpp)

add_library(mmdbullet SHARED mmdbullet.cpp ${BULLET_SOURCES})
target_include_directories(mmdbullet PRIVATE ${BULLET_SRC})
if(MSVC)
	target_compile_options(mmdbullet PRIVATE /O2 /fp:precise /W1 /MP /utf-8)
	target_compile_definitions(mmdbullet PRIVATE _CRT_SECURE_NO_WARNINGS)
endif()
