document.addEventListener('DOMContentLoaded', function() {

    // --- Typing effect for subtitle ---
    const typingElement = document.querySelector('.typing-effect');
    if (typingElement) {
        const roles = ['Software Engineer', 'Web Developer', 'Data Analyst', 'Problem Solver', 'Designer'];
        let roleIndex = 0;
        let charIndex = 0;
        let isDeleting = false;
        
        function type() {
            const currentRole = roles[roleIndex];
            
            if (isDeleting) {
                typingElement.textContent = currentRole.substring(0, charIndex - 1);
                charIndex--;
            } else {
                typingElement.textContent = currentRole.substring(0, charIndex + 1);
                charIndex++;
            }
            
            // Finished typing the current role
            if (!isDeleting && charIndex === currentRole.length) {
                isDeleting = true;
                setTimeout(type, 2000); // Pause at end
                return;
            }
            
            // Finished deleting, move to next role
            if (isDeleting && charIndex === 0) {
                isDeleting = false;
                roleIndex = (roleIndex + 1) % roles.length;
                setTimeout(type, 500); // Pause before starting next role
                return;
            }
            
            // Determine typing speed
            const speed = isDeleting ? 50 : 100;
            setTimeout(type, speed);
        }
        
        type();
    }


    // --- Animate numbers counting up (Intersection Observer) ---
    function animateNumbers() {
        const statNumbers = document.querySelectorAll('.stat-number');
        statNumbers.forEach(stat => {
            // Reset to 0 before animation starts
            const target = stat.textContent;
            if (target === '∞') return; // Skip infinity symbol
            
            const number = parseInt(target.replace('+', '')); // Get base number
            let current = 0;
            const increment = number / 50; // Calculate step size
            
            const timer = setInterval(() => {
                current += increment;
                if (current >= number) {
                    stat.textContent = target; // Set to the final value (e.g., "10+")
                    clearInterval(timer);
                } else {
                    stat.textContent = Math.floor(current) + '+';
                }
            }, 30);
        });
    }

    // Trigger animation when stats section is visible
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                animateNumbers();
                observer.unobserve(entry.target);
            }
        });
    });

    // Set up Intersection Observer to trigger animation when the stats grid is visible
    const statsGrid = document.querySelector('.stats-grid');
    if (statsGrid) {
        const observer = new IntersectionObserver((entries, observer) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    animateNumbers();
                    observer.unobserve(entry.target); // Stop observing after animation runs once
                }
            });
        }, {
            threshold: 0.5 // Trigger when 50% of the element is visible
        });

        observer.observe(statsGrid);
    }
});