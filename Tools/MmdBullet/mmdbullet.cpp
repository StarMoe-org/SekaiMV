// MMD physics for SekaiMV's stand-ins: the model's rigid bodies and six-axis spring joints in a Bullet world, built the
// way MMD and its common players (saba, MMDAgent, three.js) build them. All values are in the model's own units and axes.
// A pose is 7 floats: position x y z, rotation quaternion x y z w.

#include "btBulletDynamicsCommon.h"

#include <memory>
#include <vector>

#if defined(_WIN32)
#define MB_API extern "C" __declspec(dllexport)
#else
#define MB_API extern "C" __attribute__((visibility("default")))
#endif

namespace
{
	struct Body
	{
		std::unique_ptr<btCollisionShape> shape;
		std::unique_ptr<btDefaultMotionState> motion;
		std::unique_ptr<btRigidBody> body;
		bool kinematic = false;
	};

	struct World
	{
		btDefaultCollisionConfiguration config;
		btCollisionDispatcher dispatcher{&config};
		btDbvtBroadphase broadphase;
		btSequentialImpulseConstraintSolver solver;
		btDiscreteDynamicsWorld world{&dispatcher, &broadphase, &solver, &config};
		std::vector<Body> bodies;
		std::vector<std::unique_ptr<btTypedConstraint>> joints;
		/// Joints added from now on: their limits' error correction (0: Bullet's 0.2), and whether the two bodies collide.
		float stopErp = 0.f;
		bool linkedCollide = true;

		~World()
		{
			for (auto& j : joints) world.removeConstraint(j.get());
			for (auto& b : bodies) world.removeRigidBody(b.body.get());
		}
	};

	btTransform ToTransform(const float* p)
	{
		return btTransform(btQuaternion(p[3], p[4], p[5], p[6]), btVector3(p[0], p[1], p[2]));
	}

	void FromTransform(const btTransform& t, float* p)
	{
		const btVector3& o = t.getOrigin();
		btQuaternion q = t.getRotation();
		p[0] = o.x();
		p[1] = o.y();
		p[2] = o.z();
		p[3] = q.x();
		p[4] = q.y();
		p[5] = q.z();
		p[6] = q.w();
	}

	bool Valid(World* w, int id)
	{
		return w != nullptr && id >= 0 && id < static_cast<int>(w->bodies.size());
	}
}

MB_API int mb_version() { return 3; }

/// A world with MMD's gravity (the caller gives it, normally 0 -98 0) and the solver's iteration count (Bullet's 10).
MB_API void* mb_create(float gx, float gy, float gz, int iterations)
{
	auto* w = new World();
	w->world.setGravity(btVector3(gx, gy, gz));
	if (iterations > 0) w->world.getSolverInfo().m_numIterations = iterations;
	return w;
}

MB_API void mb_destroy(void* handle)
{
	delete static_cast<World*>(handle);
}

/// Shape 0 sphere (radius size[0]), 1 box (half sides), 2 capsule (radius size[0], height between the caps size[1], along Y).
/// Kinematic bodies follow the poses set on them; the others fall, collide and pull on their joints. Group is the body's
/// bit, mask the bits of the groups it collides with. Returns the body's id.
MB_API int mb_add_body(void* handle, int shape, const float* size, float mass, const float* pose, float linearDamping,
	float angularDamping, float restitution, float friction, int group, int mask, int kinematic)
{
	auto* w = static_cast<World*>(handle);
	Body b;
	switch (shape)
	{
		case 0:
			b.shape = std::make_unique<btSphereShape>(btMax(size[0], 1e-4f));
			break;
		case 1:
			b.shape = std::make_unique<btBoxShape>(btVector3(btMax(size[0], 1e-4f), btMax(size[1], 1e-4f), btMax(size[2], 1e-4f)));
			break;
		default:
			b.shape = std::make_unique<btCapsuleShape>(btMax(size[0], 1e-4f), btMax(size[1], 0.f));
			break;
	}
	b.kinematic = kinematic != 0;
	btScalar m = b.kinematic ? 0.f : btMax(mass, 1e-4f);
	btVector3 inertia(0, 0, 0);
	if (m != 0.f) b.shape->calculateLocalInertia(m, inertia);
	b.motion = std::make_unique<btDefaultMotionState>(ToTransform(pose));
	btRigidBody::btRigidBodyConstructionInfo info(m, b.motion.get(), b.shape.get(), inertia);
	info.m_linearDamping = linearDamping;
	info.m_angularDamping = angularDamping;
	info.m_restitution = restitution;
	info.m_friction = friction;
	info.m_additionalDamping = true;
	b.body = std::make_unique<btRigidBody>(info);
	if (b.kinematic) b.body->setCollisionFlags(b.body->getCollisionFlags() | btCollisionObject::CF_KINEMATIC_OBJECT);
	b.body->setSleepingThresholds(0.01f, btRadians(0.1f));
	b.body->setActivationState(DISABLE_DEACTIVATION);
	w->world.addRigidBody(b.body.get(), group, mask);
	w->bodies.push_back(std::move(b));
	return static_cast<int>(w->bodies.size()) - 1;
}

/// Bullet's six-axis spring joint between two bodies, its frame at pose (where both bodies are now). limits: slide min
/// xyz, slide max xyz, turn min xyz, turn max xyz (radians); springs: slide xyz, turn xyz (0: none). Returns the joint's
/// index, or -1.
MB_API int mb_add_joint(void* handle, int a, int b, const float* pose, const float* limits, const float* springs)
{
	auto* w = static_cast<World*>(handle);
	if (!Valid(w, a) || !Valid(w, b) || a == b) return -1;
	btRigidBody* ra = w->bodies[a].body.get();
	btRigidBody* rb = w->bodies[b].body.get();
	btTransform frame = ToTransform(pose);
	btTransform inA = ra->getWorldTransform().inverse() * frame;
	btTransform inB = rb->getWorldTransform().inverse() * frame;
	auto joint = std::make_unique<btGeneric6DofSpringConstraint>(*ra, *rb, inA, inB, true);
	joint->setLinearLowerLimit(btVector3(limits[0], limits[1], limits[2]));
	joint->setLinearUpperLimit(btVector3(limits[3], limits[4], limits[5]));
	joint->setAngularLowerLimit(btVector3(limits[6], limits[7], limits[8]));
	joint->setAngularUpperLimit(btVector3(limits[9], limits[10], limits[11]));
	for (int i = 0; i < 6; i++)
	{
		if (springs[i] == 0.f) continue;
		joint->enableSpring(i, true);
		joint->setStiffness(i, springs[i]);
	}
	if (w->stopErp > 0.f)
	{
		for (int i = 0; i < 6; i++) joint->setParam(BT_CONSTRAINT_STOP_ERP, w->stopErp, i);
	}
	w->world.addConstraint(joint.get(), !w->linkedCollide);
	w->joints.push_back(std::move(joint));
	return static_cast<int>(w->joints.size()) - 1;
}

/// Options for the joints added after it: 1 = limit error correction per step (0: Bullet's 0.2; three.js's MMD player
/// uses 0.475), 2 = whether two jointed bodies may collide (0 or 1; MMD players keep them apart).
MB_API void mb_set_option(void* handle, int key, float value)
{
	auto* w = static_cast<World*>(handle);
	if (key == 1) w->stopErp = value;
	else if (key == 2) w->linkedCollide = value != 0.f;
}

/// How far each joint (in the order added) is pulled past its slide limits, in model units: 0 while it holds.
MB_API void mb_joint_errors(void* handle, int count, float* out)
{
	auto* w = static_cast<World*>(handle);
	int n = static_cast<int>(w->joints.size());
	for (int i = 0; i < count; i++)
	{
		if (i >= n)
		{
			out[i] = 0.f;
			continue;
		}
		auto* j = static_cast<btGeneric6DofSpringConstraint*>(w->joints[i].get());
		j->calculateTransforms();
		btVector3 lo, hi;
		j->getLinearLowerLimit(lo);
		j->getLinearUpperLimit(hi);
		btScalar sum = 0.f;
		for (int k = 0; k < 3; k++)
		{
			btScalar d = j->getRelativePivotPosition(k);
			btScalar e = 0.f;
			if (lo[k] <= hi[k]) e = d > hi[k] ? d - hi[k] : d < lo[k] ? lo[k] - d : 0.f;
			sum += e * e;
		}
		out[i] = btSqrt(sum);
	}
}

/// Kinematic bodies: where they are for the next step (their speed comes from the move). With reset, any body is put
/// there at rest, its contacts forgotten.
MB_API void mb_set_poses(void* handle, int count, const int* ids, const float* poses, int reset)
{
	auto* w = static_cast<World*>(handle);
	for (int i = 0; i < count; i++)
	{
		if (!Valid(w, ids[i])) continue;
		Body& b = w->bodies[ids[i]];
		btTransform t = ToTransform(poses + 7 * i);
		b.motion->setWorldTransform(t);
		if (!reset) continue;
		btRigidBody* r = b.body.get();
		r->setWorldTransform(t);
		r->setInterpolationWorldTransform(t);
		r->setLinearVelocity(btVector3(0, 0, 0));
		r->setAngularVelocity(btVector3(0, 0, 0));
		r->setInterpolationLinearVelocity(btVector3(0, 0, 0));
		r->setInterpolationAngularVelocity(btVector3(0, 0, 0));
		r->clearForces();
		w->world.getBroadphase()->getOverlappingPairCache()->cleanProxyFromPairs(r->getBroadphaseHandle(), &w->dispatcher);
	}
}

/// One step of dt seconds.
MB_API void mb_step(void* handle, float dt)
{
	auto* w = static_cast<World*>(handle);
	if (dt > 0.f) w->world.stepSimulation(dt, 0, dt);
}

MB_API void mb_get_poses(void* handle, int count, const int* ids, float* poses)
{
	auto* w = static_cast<World*>(handle);
	for (int i = 0; i < count; i++)
	{
		if (Valid(w, ids[i])) FromTransform(w->bodies[ids[i]].body->getWorldTransform(), poses + 7 * i);
	}
}
