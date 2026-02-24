import 'package:flutter/material.dart';
class BriskHomepage extends StatefulWidget {
  const BriskHomepage({super.key});

  @override
  State<BriskHomepage> createState() => _BriskHomepageState();
}

class _BriskHomepageState extends State<BriskHomepage> {
  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: const Color(0xFFF3F3F3),
      appBar: AppBar(
        backgroundColor: Colors.white,
        elevation: 0,
        leading: const Icon(Icons.person, color: Colors.black),
        title: Image.asset("assets/images/brisk.png",cacheHeight: 100,cacheWidth: 100,
        ),
        centerTitle: true,
        actions: const [
          Padding(
            padding: EdgeInsets.only(right: 16),
            child: Icon(Icons.tune_sharp, color:Color(0xFF1A1F3C) ),
          )
        ],
      ),
      floatingActionButton: FloatingActionButton(
        backgroundColor: Colors.purple.shade100,
        onPressed: () {},
        child: const Icon(Icons.edit, color: Colors.black),
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(16),
        child: Column(
          children: [
            _topInfoCard(),
            const SizedBox(height: 16),
            _bannerImage(),
            const SizedBox(height: 16),
            _controlGrid(),
            const SizedBox(height: 16),
            _bottomControls(),
          ],
        ),
      ),
    );
  }

  // 🔹 Top info card
  Widget _topInfoCard() {
    return Container(
      padding: const EdgeInsets.all(16),
      decoration: BoxDecoration(
        gradient: const LinearGradient(
          colors: [Color(0xFF1A1F3C), Color(0xFF4A3F8C)],
        ),
        borderRadius: BorderRadius.circular(20),
      ),
      child: Row(
        children: [
          Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: const [
              Text(
                "12:42",
                style: TextStyle(
                  color: Colors.white,
                  fontSize: 32,
                  fontWeight: FontWeight.bold,
                ),
              ),
              Text(
                "Friday, 12 Feb\n24° | Bengaluru",
                style: TextStyle(color: Colors.white70),
              ),
            ],
          ),
          const Spacer(),
          CircleAvatar(
            radius: 25,
            child: Image.asset(
"assets/images/girl.webp",cacheWidth: 50,cacheHeight: 50,fit: BoxFit.cover,
            ),
          ),
          const SizedBox(width: 8),
          const Text(
            "CLIENT NAME",
            style: TextStyle(color: Colors.white),
          ),
        ],
      ),
    );
  }

  // 🔹 Banner image
  Widget _bannerImage() {
    return ClipRRect(
      borderRadius: BorderRadius.circular(20),
      child: Image.network(
        "https://images.unsplash.com/photo-1535930749574-1399327ce78f",
        height: 200,
        width: double.infinity,
        fit: BoxFit.cover,
      ),
    );
  }

  // 🔹 Grid controls
  Widget _controlGrid() {
    return GridView.count(
      crossAxisCount: 3,
      shrinkWrap: true,
      physics: const NeverScrollableScrollPhysics(),
      crossAxisSpacing: 12,
      mainAxisSpacing: 12,
      children: List.generate(6, (index) {
        return Container(
          decoration: BoxDecoration(
            gradient: const LinearGradient(
              colors: [Color(0xFF1A1F3C), Color(0xFF4A3F8C)],
            ),
            borderRadius: BorderRadius.circular(16),
          ),
          child: const Center(
            child: Icon(Icons.circle, color: Colors.white),
          ),
        );
      }),
    );
  }

  // 🔹 Bottom controls
  Widget _bottomControls() {
    return Container(
      padding: const EdgeInsets.symmetric(vertical: 16),
      decoration: BoxDecoration(
        gradient: const LinearGradient(
          colors: [Color(0xFF1A1F3C), Color(0xFF4A3F8C)],
        ),
        borderRadius: BorderRadius.circular(24),
      ),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.spaceEvenly,
        children: const [
          Icon(Icons.notifications, color: Colors.white),
          Icon(Icons.ac_unit, color: Colors.white),
          Icon(Icons.lightbulb, color: Colors.white),
          Icon(Icons.pause, color: Colors.white),
          Icon(Icons.skip_previous, color: Colors.white),
          Icon(Icons.skip_next, color: Colors.white),
        ],
      ),
    );
  }
}