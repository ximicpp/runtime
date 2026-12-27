// clang -O2 rwlock.c && ./a.out        prints "stuck", with "./a.out nosignals" it prints "ok"
#include <pthread.h>
#include <signal.h>
#include <stdatomic.h>
#include <stdio.h>
#include <unistd.h>

#define THREADS 8

static pthread_rwlock_t lock = PTHREAD_RWLOCK_INITIALIZER;
static atomic_long count;

static void handler(int signal) { }

static void* run(void* arg)
{
    for (unsigned i = 0; ; i++)
    {
        if (i % 4 == 0)
            pthread_rwlock_wrlock(&lock);
        else
            pthread_rwlock_rdlock(&lock);
        count++;
        pthread_rwlock_unlock(&lock);
    }
}

int main(int argc, char** argv)
{
    pthread_t threads[THREADS];
    struct sigaction action = { .sa_handler = handler, .sa_flags = SA_RESTART };
    sigaction(SIGUSR1, &action, NULL);
    for (int i = 0; i < THREADS; i++)
        pthread_create(&threads[i], NULL, run, NULL);

    for (int second = 0; second < 10; second++)
    {
        long before = count;
        for (int i = 0; i < 1000; i++)
        {
            for (int t = 0; argc == 1 && t < THREADS; t++)
                pthread_kill(threads[t], SIGUSR1);
            usleep(1000);
        }
        if (count == before)
        {
            printf("stuck after %ld locks\n", before);
            return 1;
        }
    }
    printf("ok, %ld locks\n", (long)count);
    return 0;
}
