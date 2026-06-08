const throttle = (func, limit) => {
    let lastFunc;
    let lastRan;
    return function() {
        const context = this;
        const args = arguments;
        if (!lastRan) {
            func.apply(context, args);
            lastRan = Date.now();
        } else {
            clearTimeout(lastFunc);
            lastFunc = setTimeout(function() {
                if ((Date.now() - lastRan) >= limit) {
                    func.apply(context, args);
                    lastRan = Date.now();
                }
            }, limit - (Date.now() - lastRan));
        }
    }
}

// --- Smoke trail creation logic (separate function) ---
const createSmokeParticle = (e) => {
    const smoke = document.createElement('div');
    smoke.className = 'smoke-particle';
    smoke.style.left = e.clientX + 'px';
    smoke.style.top = e.clientY + 'px';
    document.body.appendChild(smoke);

    setTimeout(() => {
        smoke.remove();
    }, 2000); // Matches the CSS animation duration
};

// --- Apply Throttling to mousemove ---
document.addEventListener('mousemove', throttle(createSmokeParticle, 50)); 


// Custom cursor follow
const cursor = document.querySelector('.custom-cursor');
const button = document.querySelector('.enter-button'); 

if (cursor) {
    document.addEventListener('mousemove', (e) => {
        cursor.style.left = e.clientX + 'px';
        cursor.style.top = e.clientY + 'px';
    });

    // Cursor click effect
    document.addEventListener('mousedown', () => {
        cursor.classList.add('clicked');
    });

    document.addEventListener('mouseup', () => {
        cursor.classList.remove('clicked');
    });
}


// Button hover and navigation effect
if (button && cursor) {
    button.addEventListener('mouseenter', () => {
        cursor.style.transform = 'scale(2)';
    });
    
    button.addEventListener('mouseleave', () => {
        cursor.style.transform = 'scale(1)';
    });

    button.addEventListener('click', (e) => {
        e.preventDefault(); 
        
        cursor.style.opacity = '0';
        
        setTimeout(() => {
            window.location.href = button.href; 
        }, 100); 
    });
}