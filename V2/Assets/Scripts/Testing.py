class PseudoRandomGenerator:
    def __init__(self, seed, a, b, c, m):
        self.state = seed
        self.a = a
        self.b = b
        self.c = c
        self.m = m

    def hash_function(self, value):
        # A simple hash function for illustration purposes
        return hash(value) % self.m

    def generate(self):
        linear_congruential_result = self.a * (self.state ** 2) + self.b * self.state + self.c
        hashed_result = self.hash_function(linear_congruential_result)
        self.state = hashed_result
        return hashed_result

# Example usage:
seed_value = 42
a_value = 1664525
b_value = 1013904223
c_value = 138759235
m_value = 2**32

prng = PseudoRandomGenerator(seed_value, a_value, b_value, c_value, m_value)

# Generating 10 pseudo-random numbers
for _ in range(10):
    random_number = prng.generate()
    print(random_number)